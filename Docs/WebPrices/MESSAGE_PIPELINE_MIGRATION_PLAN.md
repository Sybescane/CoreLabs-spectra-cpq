# WebPrices Message Pipeline Migration Plan

## Цель

Перевести WebPrices с одной крупной операции `ProcessWebPriceJob(jobId)` на набор маленьких идемпотентных RabbitMQ-сообщений, чтобы обработка больших Excel-файлов масштабировалась горизонтально и не зависела от глобальных job/item lock-ов в доменной модели.

## Архитектурные решения

- Outbox делаем модульным: у каждого модуля монолита свой outbox в собственной БД.
- Для WebPrices outbox хранится в `WebPricesPostgres`.
- Inbox на первом этапе не делаем.
- Все RabbitMQ-сообщения должны наследоваться от базового типа с `MessageId`; позже туда можно добавить `CorrelationId`.
- Сообщения должны быть маленькими: только identifiers и минимальная мета-информация.
- Тяжелые данные остаются в PostgreSQL/S3/Minio, не в RabbitMQ payload.
- Все consumers должны быть идемпотентными: повторная доставка сообщения не должна повторно оплачивать внешний запрос или портить состояние.
- Cancel не удаляет и не инвалидирует оплаченные deferred Yandex operations. При resume существующие `OperationId`/links переиспользуются.

## Целевой pipeline

1. API принимает Excel, сохраняет файл в S3/Minio, создает `WebPriceJob` и пишет outbox-сообщение `WebPriceJobItemsExtractionRequested`.
2. Consumer extraction-сообщения достает файл из S3, читает Excel, создает `WebPriceJobItem` пачками и пишет outbox-сообщения `WebPriceJobItemProcessingRequested`.
3. Item processing consumer загружает job/item и выбирает стратегию:
   - Sync: вызывает Yandex sync search, сохраняет links, пишет `WebPriceLinksReady`.
   - Deferred: переиспользует существующий `WebPriceSearchRequest`, если возможно; иначе отправляет submit в Yandex, сохраняет `OperationId` и `NextPollAt`.
4. Quartz scheduler выбирает due `WebPriceSearchRequest` и публикует `WebPriceSearchPollRequested`.
5. Poll consumer опрашивает Yandex:
   - `Running`: обновляет `NextPollAt` с backoff.
   - `Completed`: сохраняет links, пишет `WebPriceLinksReady`.
   - `Failed`: помечает request/item ошибкой, если нет reusable результата.
6. Links consumer извлекает цены по 5-10 ссылкам одного item в рамках одного сообщения, считает итоговую цену и завершает item.
7. Finalization scheduler периодически ищет jobs, где все items terminal, переводит job в finalizing и генерирует result Excel.

## Cancel и Resume

### Cancel

- `WebPriceJob` переводится в `Cancelled`.
- Незавершенные items переводятся в `Cancelled`.
- `WebPriceSearchRequest` не отменяются физически и не удаляются: оплаченные `OperationId` могут пригодиться после resume.
- Consumers при получении старых сообщений проверяют состояние job и делают no-op, если job cancelled.

### Resume

- Job получает новый `RunId`.
- Cancelled/non-terminal items восстанавливаются в подходящий статус:
  - есть completed links -> `LinksReady`;
  - есть waiting/submitted request с `OperationId` -> `WaitingSearchResult`;
  - нет reusable request -> `Pending`.
- Старые RabbitMQ-сообщения невозможно отозвать, поэтому handlers сравнивают `RunId` и/или текущее состояние БД.
- Reusable paid request не должен приводить к повторному submit в Yandex.

## Этапы миграции

### Этап 1. Outbox substrate

- Добавить базовый тип RabbitMQ-сообщений с `MessageId`.
- Добавить WebPrices outbox table в `WebPricesPostgres`.
- Добавить EF entity/config/repository для записи outbox-сообщений.
- Зарегистрировать outbox в DI.
- Не переключать текущие handlers на outbox в этом этапе.

Статус: реализовано.

### Этап 2. Outbox publisher

- Добавить Quartz job, который публикует unpublished outbox messages в RabbitMQ.
- Для конкурентного publisher-а использовать PostgreSQL row-level locking: `SELECT ... FOR UPDATE SKIP LOCKED` внутри транзакции.
- Добавить retry/backoff для публикации.
- Добавить DLQ/diagnostics для сообщений, которые не удается опубликовать.

Статус: реализован Quartz publisher с `FOR UPDATE SKIP LOCKED`, retry/backoff и сохранением ошибки в outbox. Отдельная DLQ пока не реализована.

### Этап 3. Submit API split

- Изменить submit flow: API сохраняет файл и создает job, но не читает Excel и не создает 4k items.
- Публиковать через outbox `WebPriceJobItemsExtractionRequested`.

Статус: реализовано. Submit flow сохраняет source Excel, создает `WebPriceJob` без items и пишет outbox-сообщение `WebPriceJobItemsExtractionRequested`.

### Этап 4. Items extraction consumer

- Consumer достает Excel из S3, читает товары, создает items batch-ами.
- Для каждого item пишет outbox `WebPriceJobItemProcessingRequested`.

Статус: реализовано. `WebPriceJobItemsExtractionRequested` обрабатывается отдельным worker consumer-ом, items создаются только для отсутствующих строк, а processing-сообщения пишутся через outbox.

### Этап 5. Item processing messages

- Добавить `WebPriceJobItemProcessingRequested`.
- Реализовать sync/deferred branch на уровне одного item.
- Для deferred обязательно переиспользовать существующий request/result.

Статус: реализовано. `WebPriceJobItemProcessingRequested` обрабатывается отдельным worker consumer-ом; sync item обрабатывается старой search/extraction логикой для одного item, deferred item создает или переиспользует `WebPriceSearchRequest` без повторного paid submit при наличии reusable request.

### Этап 6. Poll messages

- Quartz больше не вызывает `ProcessWebPriceJobCommand`.
- Quartz публикует `WebPriceSearchPollRequested` для due requests.
- Poll consumer сохраняет links или переносит следующий poll.

Статус: реализовано. Deferred scheduler выбирает due `WebPriceSearchRequest` по id и напрямую публикует `WebPriceSearchPollRequested` в RabbitMQ; outbox здесь не используется, потому что scheduler не фиксирует бизнес-изменение в БД. Отдельный Rabbit consumer вызывает `PollWebPriceSearchRequestCommand`, который опрашивает Yandex, сохраняет links в request при `Completed`, переносит `NextPollAt` при `Running` или помечает request/item ошибкой при `Failed`.

### Этап 7. Links extraction messages

- Добавить links storage.
- `WebPriceLinksReady` запускает extraction по ссылкам одного item.
- Item завершается как `Found`, `NoLinks`, `NoPriceFound` или `SearchFailed`.

Статус: реализовано. Добавлена таблица `web_price_search_links` для сохранения ссылок по item; sync/deferred/poll flow сохраняют links и через outbox публикуют `WebPriceLinksReady`. Отдельный Rabbit consumer вызывает `ExtractWebPriceLinksCommand`, который извлекает цены по ссылкам одного item и завершает item как `Found`, `NoLinks`, `NoPriceFound` или `SearchFailed`.

### Этап 8. Finalization scheduler

- Scheduler ищет jobs со всеми terminal items.
- Атомарно переводит job в finalizing.
- Генерирует result Excel.
- Завершает job как `Completed` или `CompletedWithErrors`.

Статус: реализовано. Добавлен Quartz scheduler `WebPriceJobFinalizationJob`, который периодически ищет ids готовых к финализации jobs и публикует `WebPriceJobFinalizationRequested` в RabbitMQ для каждой найденной job. Отдельный consumer обрабатывает одно сообщение и вызывает `FinalizeWebPriceJobCommand`. Handler получает job с items через `SELECT ... FOR UPDATE SKIP LOCKED` по конкретному `JobId`, отдельной read-проекцией читает `WebPriceItemResult` для Excel, генерирует итоговый файл и завершает job как `Completed` или `CompletedWithErrors`. `LockedUntil` в выборе jobs не используется.

## Основные риски

- Без outbox возможны stuck-состояния между DB commit и Rabbit publish.
- Без идемпотентности возможны повторные paid submit в Yandex.
- Без `RunId` старые сообщения после resume могут изменить новую попытку.
- Слишком высокая consumer concurrency может перегрузить Yandex, внешние сайты или БД.
- Финализация должна быть защищена от двойной генерации result-файла.
