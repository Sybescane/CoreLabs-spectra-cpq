# WebPrices Database Schema

Схема хранится в PostgreSQL контексте WebPrices. EF Core mapping находится в `Core.CPQ.WebPrices.Infrastructure/Persistence/Configurations`.

## ER Diagram

```mermaid
erDiagram
    web_price_jobs ||--o{ web_price_job_items : contains
    web_price_job_items ||--o{ web_price_job_candidates : has
    web_price_job_items ||--o{ web_price_search_requests : creates
    web_price_job_items ||--o| web_price_search_links : stores
    web_price_outbox_messages }o--|| rabbitmq_exchange : publishes

    web_price_jobs {
        uuid Id PK
        uuid CompanyId
        string OriginalFileName
        string SourceObjectName
        string ResultObjectName
        string Status
        int MaxLinks
        string SearchMode
        string ProductColumn
        datetime StartedAt
        datetime FinishedAt
        datetime CancelledAt
        string LastError
        uuid AuditInfo_CreatedBy
        datetime AuditInfo_CreatedAt
        datetime AuditInfo_UpdatedAt
    }

    web_price_job_items {
        uuid Id PK
        uuid JobId FK
        int RowNumber
        string ProductId
        string Query
        string Status
        string Error
        uuid ActiveSearchRequestId
        int Attempts
        datetime StartedAt
        datetime FinishedAt
    }

    web_price_job_candidates {
        uuid Id PK
        uuid JobItemId FK
        decimal UnitPrice
        string Currency
        string Unit
        decimal SourcePrice
        string SourceCurrency
        string SourceUnit
        decimal ConversionFactor
        string SourceName
        string SourceDomain
        string SourceUrl
        string SearchTitle
        string ExtractedProductName
        string ExtractionMethod
        int SourcePriority
        string SourcePriorityReason
    }

    web_price_search_requests {
        uuid Id PK
        uuid JobId
        uuid JobItemId
        string Status
        string Query
        int MaxLinks
        string OperationId
        jsonb LinksJson
        string Error
        datetime CreatedAt
        datetime SubmittedAt
        datetime LastPolledAt
        datetime NextPollAt
        datetime FinishedAt
        int PollAttempts
    }

    web_price_search_links {
        uuid Id PK
        uuid JobId
        uuid JobItemId
        jsonb LinksJson
        datetime CreatedAt
        datetime UpdatedAt
    }

    web_price_outbox_messages {
        uuid Id PK
        uuid MessageId
        string Exchange
        string RoutingKey
        string MessageType
        string ClrType
        jsonb Payload
        bool Persistent
        datetime CreatedAt
        datetime AvailableAt
        datetime PublishedAt
        int PublishAttempts
        string LastError
    }

    rabbitmq_exchange {
        string Name
    }
```

## Tables

### `web_price_jobs`

Одна запись на загруженный Excel-файл.

Ключевые поля:

- `Id` - id job.
- `CompanyId` - компания, для которой запущен поиск.
- `OriginalFileName` - имя исходного файла пользователя.
- `SourceObjectName` - object name исходного файла в bucket `webprices`.
- `ResultObjectName` - object name итогового файла, заполняется после finalization.
- `Status` - `Queued`, `Running`, `Completed`, `CompletedWithErrors`, `Failed`, `Cancelled`.
- `MaxLinks` - лимит ссылок на одну строку.
- `SearchMode` - `Sync` или `Deferred`.
- `ProductColumn` - выбранная колонка Excel, если задана.
- `StartedAt`, `FinishedAt`, `CancelledAt`, `LastError`.
- `AuditInfo` owned fields.

Индексы:

- `CompanyId`.
- `Status`.
- `SearchMode`.

### `web_price_job_items`

Одна запись на строку товара из Excel.

Ключевые поля:

- `JobId` - parent job.
- `RowNumber` - номер строки в исходном Excel.
- `ProductId` - id товара или технический id reader-а.
- `Query` - поисковый запрос.
- `Status` - `Pending`, `Processing`, `WaitingSearchResult`, `Found`, `NoLinks`, `NoPriceFound`, `SearchFailed`, `Cancelled`.
- `Error` - ошибка или причина отсутствия цены.
- `ActiveSearchRequestId` - active deferred request.
- `Attempts`, `StartedAt`, `FinishedAt`.

Индексы:

- `JobId`.
- unique `(JobId, RowNumber)`.
- `Status`.
- `ActiveSearchRequestId`.

### `web_price_job_candidates`

Все найденные валидные цены по строке.

Ключевые поля:

- `JobItemId` - parent item.
- `UnitPrice`, `Currency`, `Unit` - нормализованная цена, по ней считаются min/max.
- `SourcePrice`, `SourceCurrency`, `SourceUnit` - исходная цена со страницы.
- `ConversionFactor` - коэффициент, если была конвертация единиц.
- `SourceName`, `SourceDomain`, `SourceUrl` - данные источника.
- `SearchTitle` - title из поисковой выдачи.
- `ExtractedProductName` - имя товара, найденное parser-ом на странице.
- `ExtractionMethod` - способ извлечения цены.
- `SourcePriority` - приоритет источника для выбора итоговой цены.
- `SourcePriorityReason` - причина назначения приоритета источника.

Индексы:

- `JobItemId`.

### `web_price_search_requests`

Состояние deferred поисковых операций.

Ключевые поля:

- `JobId`, `JobItemId`.
- `Status` - `Created`, `Waiting`, `Completed`, `Failed`, `Cancelled`.
- `Query`, `MaxLinks`.
- `OperationId` - внешний id Yandex deferred operation.
- `LinksJson` - поисковая выдача при completed result.
- `CreatedAt`, `SubmittedAt`, `LastPolledAt`, `NextPollAt`, `FinishedAt`.
- `PollAttempts`.
- `Error`.

Индексы:

- `JobId`.
- `JobItemId`.
- `(Status, NextPollAt)` для scheduler-а.
- `OperationId`.
- `(JobItemId, Status)` для переиспользования request/result.

### `web_price_search_links`

Кеш ссылок, готовых к page extraction.

Ключевые поля:

- `JobId`, `JobItemId`.
- `LinksJson` - массив search links.
- `CreatedAt`, `UpdatedAt`.

Индексы:

- `JobId`.
- unique `JobItemId`.

### `web_price_outbox_messages`

Module outbox для RabbitMQ сообщений WebPrices.

Ключевые поля:

- `MessageId` - id сообщения, unique.
- `Exchange`, `RoutingKey`.
- `MessageType`, `ClrType`.
- `Payload` - JSON payload.
- `Persistent`.
- `CreatedAt`, `AvailableAt`, `PublishedAt`.
- `PublishAttempts`, `LastError`.

Индексы:

- unique `MessageId`.
- `(PublishedAt, AvailableAt)` для publisher-а.

## Migration Notes

- `20260706082006_WebPricesOutbox` добавила outbox table.
- `20260730085252_WebPriceCandidateUnits` добавила поля единиц, исходной цены и коэффициента конвертации в `web_price_job_candidates`.
- `20260730205058_RemoveWebPriceJobItemPrice` удалила денормализованные `Price` и `Currency` из `web_price_job_items`; цены строки теперь живут только в `web_price_job_candidates`.
- `20260730211841_AddWebPriceCandidatePriorities` добавила приоритет источника и причину приоритета в `web_price_job_candidates`.
- Предыдущие правки "Цена по запросу" не требуют отдельной таблицы: это статус `NoPriceFound` плюс диагностическое сообщение в `web_price_job_items.Error`.

## Что Не Хранится В БД

- Сами Excel-файлы хранятся в файловом хранилище в bucket `webprices`.
- HTML страниц поставщиков не сохраняется.
- Итоговые selected/min/max колонки Excel не хранятся отдельно, они вычисляются из candidates при finalization.
