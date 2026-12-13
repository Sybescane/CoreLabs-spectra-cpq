# WebPrices

Документация модуля WebPrices собрана в этой директории.

## Основные документы

- [ARCHITECTURE.md](ARCHITECTURE.md) - архитектура, RabbitMQ topology, outbox, Quartz jobs и сквозные диаграммы обработки.
- [BUSINESS_RULES.md](BUSINESS_RULES.md) - бизнесовые правила: как читаем Excel, ищем цены, нормализуем единицы и что выводим в итоговый файл.
- [DATABASE_SCHEMA.md](DATABASE_SCHEMA.md) - схема PostgreSQL таблиц WebPrices и связи между ними.

## Дополнительные документы

- [ASYNC_WEB_PRICE_SEARCH.md](ASYNC_WEB_PRICE_SEARCH.md) - описание асинхронного сценария, API и стоимости внешних Yandex Search запросов.
- [MESSAGE_PIPELINE_MIGRATION_PLAN.md](MESSAGE_PIPELINE_MIGRATION_PLAN.md) - план миграции на message pipeline и текущий статус этапов.
- [BACKLOG.md](BACKLOG.md) - переходная ссылка на общий backlog `../../RELIABILITY_BACKLOG.md`.

## Кодовые точки входа

- `Core.CPQ.WebPrices.Api/Controllers/WebPricesController.cs` - HTTP API.
- `Core.CPQ.WebPrices.Contract/Messages/WebPricesRabbitMqTopology.cs` - имена exchange, routing keys и queues.
- `Core.CPQ.WebPrices.Application/Handlers` - CQRS handlers основного pipeline.
- `Core.CPQ.WebPrices.Worker/Consumers` - RabbitMQ consumers.
- `Core.CPQ.WebPrices.Worker/Schedulers` - Quartz schedulers для polling и finalization.
- `Core.CPQ.WebPrices.Infrastructure/Persistence/Configurations` - EF Core mapping таблиц.
- `Core.CPQ.WebPrices.Infrastructure/Excel/ClosedXmlWebPriceResultWriter.cs` - итоговый Excel.
