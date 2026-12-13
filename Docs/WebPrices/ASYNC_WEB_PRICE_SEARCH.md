# Асинхронное Получение Цен На Продукты

Документ описывает пользовательский сценарий, HTTP API и стоимость внешних поисковых запросов. Подробная архитектура RabbitMQ вынесена в [ARCHITECTURE.md](ARCHITECTURE.md), бизнесовые правила расчета результата - в [BUSINESS_RULES.md](BUSINESS_RULES.md).

Дата актуализации раздела стоимости: 2026-07-01.

## Цель

Фича WebPrices автоматизирует первичный сбор интернет-цен по списку товаров из Excel. Пользователь загружает `.xlsx`, система создает background job, ищет цены по строкам, сохраняет найденные candidates и после завершения дает скачать итоговый Excel.

## Основной Сценарий

1. Пользователь загружает Excel через `POST /api/v1/web-prices/jobs`.
2. API сохраняет исходный файл в bucket `webprices`.
3. API создает `WebPriceJob` и возвращает `202 Accepted` с `jobId`.
4. Worker в фоне читает строки Excel и создает `WebPriceJobItem`.
5. Для каждой строки worker получает поисковые ссылки в `Sync` или `Deferred` режиме.
6. Worker загружает найденные страницы и извлекает цены.
7. Система сохраняет все валидные candidates.
8. Finalization scheduler создает итоговый Excel.
9. Пользователь скачивает результат через `GET /api/v1/web-prices/jobs/{jobId}/result`.

## HTTP API

Базовый route: `/api/v1/web-prices`.

| Method | Route | Назначение |
| --- | --- | --- |
| `GET` | `/jobs` | список jobs текущей компании |
| `POST` | `/jobs` | загрузить Excel и создать job |
| `GET` | `/jobs/{jobId}` | получить статус и прогресс job |
| `GET` | `/jobs/{jobId}/source` | скачать исходный Excel |
| `GET` | `/jobs/{jobId}/result` | скачать итоговый Excel |
| `POST` | `/jobs/{jobId}/cancel` | отменить job |
| `POST` | `/jobs/{jobId}/resume` | возобновить failed/cancelled job |

## Search Modes

`WebPriceSearchProcessingOptions.SearchMode` определяет режим новых jobs:

- `Sync` - один item сразу получает поисковую выдачу и публикует `WebPriceLinksReady`.
- `Deferred` - для item создается `WebPriceSearchRequest`, внешний `OperationId` сохраняется в БД, а результат забирает scheduler.

Режим сохраняется в `WebPriceJob.SearchMode`, поэтому изменение конфигурации влияет только на новые jobs.

```mermaid
flowchart TD
    A[SubmitWebPriceJobCommandHandler] --> B[Create WebPriceJob]
    B --> C[Outbox: WebPriceJobItemsExtractionRequested]
    C --> D[ExtractWebPriceJobItemsCommandHandler]
    D --> E[Outbox: WebPriceJobItemProcessingRequested per row]
    E --> F{SearchMode}
    F -->|Sync| G[SyncWebPriceJobProcessingStrategy]
    F -->|Deferred| H[DeferredWebPriceJobProcessingStrategy]
    G --> I[WebPriceLinksReady]
    H --> J[WebPriceSearchRequest + poll scheduler]
    J --> I
    I --> K[ExtractWebPriceLinksCommandHandler]
    K --> L[FinalizeWebPriceJobCommandHandler]
```

## Statuses

Job statuses:

- `Queued` - задача создана и ожидает обработки.
- `Running` - задача обрабатывается.
- `Completed` - все строки обработаны успешно.
- `CompletedWithErrors` - итоговый файл создан, но часть строк без цены или с ошибкой.
- `Failed` - ошибка уровня всей job.
- `Cancelled` - задача отменена.

Item statuses:

- `Found` - найдена хотя бы одна валидная цена.
- `NoLinks` - поисковая выдача не вернула ссылок.
- `NoPriceFound` - ссылки были, но числовую цену извлечь не удалось.
- `SearchFailed` - поиск или обработка строки завершились ошибкой.
- `WaitingSearchResult` - deferred режим ожидает внешнюю выдачу.
- `Cancelled` - строка отменена вместе с job.

В Excel статусы выводятся на русском. Особый кейс "Цена по запросу" хранится как `NoPriceFound` с диагностикой в `Error`, но отображается отдельным статусом.

## Result Excel

Итоговый файл создается на основе исходного Excel и получает отдельный лист с результатами.

Основные колонки:

- `ID`
- `Строка`
- `Запрос`
- `Статус`
- `Выбранная цена`
- `Исходная цена выбранной`
- `URL выбранной цены`
- `Источник выбранной цены`
- `Причина приоритета`
- `Минимальная цена`
- `Исходная цена минимальной`
- `URL минимальной цены`
- `Максимальная цена`
- `Исходная цена максимальной`
- `URL максимальной цены`
- `Ошибка`
- `URL источника N`

Средняя цена не считается. `selected_price` выбирается из candidates по приоритету источника, затем по минимальной нормализованной цене. `min_price` и `max_price` выбираются отдельно из нормализованных candidates. Если цена была найдена как `руб/км`, а целевая единица `м`, в итоговые price-колонки попадет цена `руб/м`, а исходное значение будет показано в `*_source_price`.

## Стоимость Внешних Запросов

Фича использует Yandex Search API для получения поисковой выдачи. Стоимость считается по количеству поисковых запросов за календарный месяц. Источник: https://aistudio.yandex.ru/docs/en/search-api/pricing.html

Важное правило: один товар в Excel примерно равен одному платному поисковому запросу Yandex Search API. Дополнительные HTTP-загрузки страниц поставщиков не являются запросами Yandex Search API, но создают нагрузку на нашу инфраструктуру.

Тарифы Yandex Search API, USD без VAT:

| Тип запроса | Стоимость за 1 000 запросов | Примерная стоимость 1 строки |
| --- | ---: | ---: |
| Daytime synchronous requests | $3.99999936 | $0.00399999936 |
| Daytime deferred requests | $0.24999996 | $0.00024999996 |
| Night-time synchronous requests | $2.99999952 | $0.00299999952 |
| Night-time deferred requests | $0.2082786552 | $0.0002082786552 |
| Image search requests | $7.4999988 | не используется |
| Synchronous requests with generative response | $41.6393376 | не используется |

Ночные тарифы применяются, по документации Yandex, с 00:00:00 до 07:59:59 UTC+3.

Для RUB в официальных примерах расчета указаны дневные ставки:

| Тип запроса | Стоимость за 1 000 запросов |
| --- | ---: |
| Daytime synchronous requests | 488 RUB |
| Daytime deferred requests | 30.5 RUB |
| Synchronous requests with generative response | 5 080 RUB |

## Пример Расчета

Если пользователь загрузил Excel на 2 000 товарных строк:

- Sync daytime: `2 000 / 1 000 * $3.99999936 = $7.99999872`.
- Deferred daytime: `2 000 / 1 000 * $0.24999996 = $0.49999992`.
- Sync daytime RUB: `2 000 / 1 000 * 488 = 976 RUB`.
- Deferred daytime RUB: `2 000 / 1 000 * 30.5 = 61 RUB`.

Для массовой пакетной обработки Excel выгоднее deferred-режим. Sync-режим проще и быстрее для небольших интерактивных задач, но дороже.

## Проверка После Изменений

Минимальный набор проверок для разработчика:

```bash
dotnet test Core.CPQ.WebPrices.Application.UnitTests/Core.CPQ.WebPrices.Application.UnitTests.csproj --no-restore
dotnet test Core.CPQ.WebPrices.Domain.UnitTests/Core.CPQ.WebPrices.Domain.UnitTests.csproj --no-restore
dotnet test Core.CPQ.WebPrices.Infrastructure.UnitTests/Core.CPQ.WebPrices.Infrastructure.UnitTests.csproj --no-restore
dotnet build Core.CPQ.API.Host/Core.CPQ.API.Host.csproj --no-restore
dotnet build Core.CPQ.Worker.Host/Core.CPQ.Worker.Host.csproj --no-restore
```
