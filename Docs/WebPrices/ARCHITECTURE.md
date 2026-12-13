# WebPrices Architecture

Документ описывает текущую архитектуру WebPrices после перехода на item-level RabbitMQ pipeline.

## Модули

| Проект | Ответственность |
| --- | --- |
| `Core.CPQ.WebPrices.Api` | HTTP endpoints для jobs, source/result download, cancel/resume. |
| `Core.CPQ.WebPrices.Contract` | Commands, queries, responses и RabbitMQ messages. |
| `Core.CPQ.WebPrices.Domain` | Агрегат `WebPriceJob`, item/search statuses, candidates, нормализация цен и единиц. |
| `Core.CPQ.WebPrices.Application` | CQRS handlers, orchestration, search strategies, outbox API. |
| `Core.CPQ.WebPrices.Infrastructure` | EF Core/PostgreSQL, Excel reader/writer, Yandex provider, HTTP page extraction. |
| `Core.CPQ.WebPrices.Worker` | RabbitMQ consumers, Quartz schedulers, outbox publisher. |

## Component View

```mermaid
flowchart LR
    User[User/UI] --> API[WebPricesController]
    API --> CQRS[Application handlers]
    CQRS --> Storage[FileStorage: webprices bucket]
    CQRS --> DB[(WebPrices PostgreSQL)]
    CQRS --> Outbox[web_price_outbox_messages]
    Outbox --> OutboxJob[WebPricesOutboxPublisherJob]
    OutboxJob --> MQ[(RabbitMQ)]
    Scheduler[Quartz schedulers] --> MQ
    MQ --> Consumers[WebPrices Worker consumers]
    Consumers --> CQRS
    CQRS --> Search[Yandex Search API]
    CQRS --> Pages[Supplier web pages]
```

## RabbitMQ Topology

Exchange: `web-prices.exchange`.

| Routing key | Queue | Message | Consumer | Handler |
| --- | --- | --- | --- | --- |
| `web-prices.job-items-extraction-requested` | `web-prices.job-items-extraction-requested` | `WebPriceJobItemsExtractionRequested` | `WebPriceJobItemsExtractionRequestedConsumer` | `ExtractWebPriceJobItemsCommandHandler` |
| `web-prices.job-item-processing-requested` | `web-prices.job-item-processing-requested` | `WebPriceJobItemProcessingRequested` | `WebPriceJobItemProcessingRequestedConsumer` | `ProcessWebPriceJobItemCommandHandler` |
| `web-prices.search-poll-requested` | `web-prices.search-poll-requested` | `WebPriceSearchPollRequested` | `WebPriceSearchPollRequestedConsumer` | `PollWebPriceSearchRequestCommandHandler` |
| `web-prices.links-ready` | `web-prices.links-ready` | `WebPriceLinksReady` | `WebPriceLinksReadyConsumer` | `ExtractWebPriceLinksCommandHandler` |
| `web-prices.job-finalization-requested` | `web-prices.job-finalization-requested` | `WebPriceJobFinalizationRequested` | `WebPriceJobFinalizationRequestedConsumer` | `FinalizeWebPriceJobCommandHandler` |

Основная бизнес-цепочка пишет сообщения через module outbox. Два scheduler-а публикуют напрямую в RabbitMQ:

- `DeferredWebPriceSearchJob` публикует `WebPriceSearchPollRequested`, потому что сам scheduler только выбирает due requests и не фиксирует бизнес-изменение.
- `WebPriceJobFinalizationJob` публикует `WebPriceJobFinalizationRequested` для jobs, где все items уже terminal.

## Submit And Item Extraction

```mermaid
sequenceDiagram
    participant User as User
    participant API as WebPricesController
    participant Submit as SubmitWebPriceJobCommandHandler
    participant Storage as FileStorage
    participant DB as PostgreSQL
    participant Outbox as Outbox
    participant MQ as RabbitMQ
    participant Consumer as JobItemsExtractionConsumer
    participant Extract as ExtractWebPriceJobItemsCommandHandler

    User->>API: POST jobs xlsx
    API->>Submit: SubmitWebPriceJobCommand
    Submit->>Storage: save source Excel
    Submit->>DB: create WebPriceJob
    Submit->>Outbox: WebPriceJobItemsExtractionRequested
    API-->>User: 202 Accepted

    Outbox->>MQ: publish due message
    MQ->>Consumer: consume
    Consumer->>Extract: ExtractWebPriceJobItemsCommand
    Extract->>Storage: read source Excel
    Extract->>DB: create WebPriceJobItem rows
    Extract->>Outbox: WebPriceJobItemProcessingRequested per item
```

## Sync Item Flow

```mermaid
sequenceDiagram
    participant MQ as RabbitMQ
    participant Consumer as ItemProcessingConsumer
    participant Handler as ProcessWebPriceJobItemCommandHandler
    participant Strategy as SyncWebPriceJobProcessingStrategy
    participant Search as IWebSearchProvider
    participant Links as WebPriceLinksReadyPublisher
    participant Outbox as Outbox
    participant Extract as ExtractWebPriceLinksCommandHandler
    participant Pages as SupplierPages
    participant DB as PostgreSQL

    MQ->>Consumer: WebPriceJobItemProcessingRequested
    Consumer->>Handler: ProcessWebPriceJobItemCommand
    Handler->>Strategy: Resolve Sync mode
    Strategy->>DB: item Processing
    Strategy->>Search: SearchAsync
    Search-->>Strategy: links
    Strategy->>Links: Publish links
    Links->>DB: upsert web_price_search_links
    Links->>Outbox: WebPriceLinksReady

    Outbox->>MQ: publish WebPriceLinksReady
    MQ->>Extract: consume WebPriceLinksReady
    Extract->>DB: load stored links
    Extract->>Pages: fetch and parse each page
    Extract->>DB: save candidates with source priority and mark item terminal
```

## Deferred Item Flow

```mermaid
sequenceDiagram
    participant Handler as ProcessWebPriceJobItemCommandHandler
    participant Strategy as DeferredWebPriceJobProcessingStrategy
    participant DB as PostgreSQL
    participant Search as IDeferredWebSearchProvider
    participant Scheduler as DeferredWebPriceSearchJob
    participant MQ as RabbitMQ
    participant Poll as PollWebPriceSearchRequestCommandHandler
    participant Links as WebPriceLinksReadyPublisher

    Handler->>Strategy: Resolve Deferred mode
    Strategy->>DB: create/reuse WebPriceSearchRequest
    Strategy->>Search: SubmitDeferredAsync
    Search-->>Strategy: OperationId
    Strategy->>DB: save Waiting request

    Scheduler->>DB: select due Waiting requests
    Scheduler->>MQ: WebPriceSearchPollRequested
    MQ->>Poll: consume WebPriceSearchPollRequested
    Poll->>Search: GetDeferredResultAsync

    alt Running
        Poll->>DB: move NextPollAt with backoff
    else Completed
        Poll->>DB: save completed links
        Poll->>Links: publish WebPriceLinksReady
    else Failed
        Poll->>DB: request Failed, item SearchFailed
    end
```

## Finalization

```mermaid
flowchart TD
    A[WebPriceJobFinalizationJob] --> B[List jobs where every item is terminal]
    B --> C[Publish WebPriceJobFinalizationRequested]
    C --> D[WebPriceJobFinalizationRequestedConsumer]
    D --> E[FinalizeWebPriceJobCommandHandler]
    E --> F[SELECT job with items FOR UPDATE SKIP LOCKED]
    F --> G{CanBeCompleted}
    G -->|No| H[No-op]
    G -->|Yes| I[Read item result projection with ordered candidates]
    I --> J[Read source Excel]
    J --> K[Write result sheet]
    K --> L[Save result Excel]
    L --> M[Complete or CompletedWithErrors]
```

`WebPriceJobCandidate.SourcePriority` назначается при обработке страницы. Текущее правило дает `etm.ru` и его поддоменам приоритет `100`, остальным источникам `0`. При finalization read projection отдает candidates в стабильном порядке: `SourcePriority DESC`, `UnitPrice ASC`, `SourceDomain`, `SourceUrl`. Excel writer показывает первый candidate как `selected_price`, а min/max считает отдельно по нормализованной цене.

## Outbox

Таблица `web_price_outbox_messages` хранит JSON payload, exchange, routing key, message id, planned availability and publish attempts. `WebPricesOutboxPublisherJob` выбирает due messages батчами через row-level locking, публикует JSON в RabbitMQ и помечает сообщение опубликованным. При ошибке публикации сохраняется `LastError`, увеличивается `PublishAttempts`, а `AvailableAt` переносится с exponential backoff.

## Idempotency Rules

- Submit создает job и первое сообщение в одной транзакции.
- Extraction items не создает дубликаты строк: существующие `RowNumber` пропускаются.
- Links publisher делает upsert `web_price_search_links` по `JobItemId`.
- Consumers перед работой перечитывают job/item/request и делают no-op, если состояние уже terminal или не соответствует ожидаемому.
- Deferred strategy переиспользует существующий `WebPriceSearchRequest` или completed links, чтобы не делать повторный paid submit.

## Statuses

Job statuses: `Queued`, `Running`, `Completed`, `CompletedWithErrors`, `Failed`, `Cancelled`.

Item statuses: `Pending`, `Processing`, `WaitingSearchResult`, `Found`, `NoLinks`, `NoPriceFound`, `SearchFailed`, `Cancelled`.

Search request statuses: `Created`, `Waiting`, `Completed`, `Failed`, `Cancelled`.
