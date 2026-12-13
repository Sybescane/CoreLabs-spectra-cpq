# Модульный Startup И Поверхности Подключения

Дата: 2026-08-03.

## Зачем Это Нужно

Сейчас запускаемые проекты (`Core.CPQ.API.Host`, `Core.CPQ.Company.API.Host`, `Core.CPQ.Worker.Host`) знают слишком много о внутренностях модулей:

- какие `appsettings` секции нужно читать;
- какие connection strings нужны конкретному модулю;
- в каком порядке вызывать `Add*Service`, `Add*Infrastructure`, `Use*Service`;
- какие части модуля нужны конкретному host;
- какие cross-module зависимости случайно подтягиваются через `Application` layer.

Это делает `Program.cs` хрупким composition root. Ошибка с `Core.CPQ.Company.API.Host` и `WebPrices` показала проблему напрямую: Company API хотел знать только системную фичу `web_price_search`, но подключил весь `WebPrices.Application`, из-за чего DI начал требовать WebPrices repositories, file storage и другие зависимости, не относящиеся к Company API.

Цель решения — сделать запускаемые проекты "глупыми": они выбирают, какие модульные поверхности поднять, но не знают внутреннюю структуру модулей.

## Основная Идея

Модуль публикует не один универсальный `AddModule(...)` с режимами через enum, а набор явных поверхностей подключения.

Примеры поверхностей:

- REST API;
- worker consumers;
- scheduled jobs;
- GraphQL;
- SOAP;
- MCP;
- отдельная read-side API поверхность;
- отдельная write-side API поверхность;
- feature catalog provider;
- любой будущий adapter/protocol без изменения общей модели.

То есть вместо:

```csharp
services.AddWebPricesModule(configuration, ModuleProfile.Api);
```

модуль предоставляет конкретные entrypoints:

```csharp
services.AddWebPricesRestApi(configuration);
app.MapWebPricesRestApi();

services.AddWebPricesWorkers(configuration);
services.AddWebPricesJobs(configuration);

services.AddWebPricesFeatureCatalog();
```

Если часть модуля переносится из монолита в отдельный host, мы переносим конкретный вызов extension method, а не переписываем внутреннюю регистрацию.

## Роль Запускаемых Проектов

Запускаемый проект должен отвечать только за сборку нужных поверхностей приложения.

Пример монолитного API host:

```csharp
builder.Services.AddCoreApiHost(builder.Configuration);

builder.Services.AddAuthRestApi(builder.Configuration);
builder.Services.AddOrganizationAccessRestApi(builder.Configuration);
builder.Services.AddProductConfiguratorRestApi(builder.Configuration);
builder.Services.AddWebPricesRestApi(builder.Configuration);
builder.Services.AddSupportRestApi(builder.Configuration);

var app = builder.Build();

app.UseCoreApiHost();

app.MapAuthRestApi();
app.MapOrganizationAccessRestApi();
app.MapProductConfiguratorRestApi();
app.MapWebPricesRestApi();
app.MapSupportRestApi();

await app.RunAsync();
```

Пример отдельного WebPrices worker host:

```csharp
builder.Services.AddCoreWorkerHost(builder.Configuration);

builder.Services.AddWebPricesWorkers(builder.Configuration);
builder.Services.AddWebPricesJobs(builder.Configuration);

var app = builder.Build();

await app.RunWebPricesWorkerAsync();
```

Пример Company API host:

```csharp
builder.Services.AddCoreApiHost(builder.Configuration);

builder.Services.AddPlatformAuthRestApi(builder.Configuration);
builder.Services.AddCompanyRestApi(builder.Configuration);
builder.Services.AddOrganizationAccessPlatformAdminSupport(builder.Configuration);
builder.Services.AddWebPricesFeatureCatalog();

var app = builder.Build();

app.MapPlatformAuthRestApi();
app.MapCompanyRestApi();

await app.RunAsync();
```

Важный момент: host выбирает поверхности, но не читает `WebPricesPostgres`, `YandexSearch`, `AdminMembership`, `Minio` и другие внутренние секции руками.

## Роль Модуля

Модуль сам должен регистрировать свои зависимости для каждой поверхности.

Например `WebPrices.RestApi`:

```csharp
public static IServiceCollection AddWebPricesRestApi(
    this IServiceCollection services,
    IConfiguration configuration)
{
    services.AddWebPricesApplication(configuration);
    services.AddWebPricesInfrastructure(configuration);
    services.AddWebPricesRestControllers();
    services.AddWebPricesOptions(configuration);

    return services;
}
```

`WebPrices.Worker`:

```csharp
public static IServiceCollection AddWebPricesWorkers(
    this IServiceCollection services,
    IConfiguration configuration)
{
    services.AddWebPricesApplication(configuration);
    services.AddWebPricesInfrastructure(configuration);
    services.AddWebPricesRabbitConsumers(configuration);

    return services;
}
```

`WebPrices.FeatureCatalog`:

```csharp
public static IServiceCollection AddWebPricesFeatureCatalog(this IServiceCollection services)
{
    services.AddSystemFeatureProvider<WebPricesFeatureProvider>();
    return services;
}
```

Общие внутренние методы (`AddWebPricesApplication`, `AddWebPricesInfrastructure`, `AddWebPricesOptions`) должны быть idempotent или безопасны для повторного вызова, потому что один host может поднимать REST API и workers одновременно.

## Работа С Конфигурацией

`Program.cs` не должен доставать настройки конкретного модуля вручную.

Плохо:

```csharp
var webPricesConnectionString = configuration.GetConnectionString("WebPricesPostgres");
services.AddWebPricesInfrastructure(webPricesConnectionString);
```

Лучше:

```csharp
services.AddWebPricesRestApi(configuration);
```

А внутри модуля:

```csharp
services
    .AddOptions<WebPricesOptions>()
    .Bind(configuration.GetSection(WebPricesOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

var connectionString = configuration.GetConnectionString("WebPricesPostgres")
    ?? throw new InvalidOperationException("ConnectionStrings:WebPricesPostgres is required.");
```

Defaults должны жить в options-классах или module defaults. Секреты и environment-specific значения остаются в host configuration/environment variables. Production secrets не должны быть зашиты в library module.

Допустимо хранить рядом с модулем пример или defaults-файл вроде `appsettings.WebPrices.example.json`, но основным источником runtime-конфигурации должен оставаться host configuration pipeline.

## Межмодульные Зависимости

Главная архитектурная граница: модуль не должен зависеть от `Application` другого модуля.

Запрещенный вариант:

```text
WebPrices.Application -> ProductConfigurator.Application
```

Допустимые варианты:

```text
WebPrices.Application -> ProductConfigurator.Contract
WebPrices.Application -> собственный port/interface
WebPrices.Infrastructure -> ProductConfigurator REST/gRPC/in-process adapter
```

Если `WebPrices` нужны данные продукта, `WebPrices.Application` объявляет свой port:

```csharp
public interface IProductCatalogGateway
{
    Task<ProductDto?> GetProductAsync(Guid productId, CancellationToken ct);
}
```

В монолите можно подключить in-process adapter:

```csharp
services.AddWebPricesProductCatalogInProcessAdapter();
```

В микросервисной конфигурации можно подключить HTTP/gRPC adapter:

```csharp
services.AddWebPricesProductCatalogHttpClient(configuration);
```

Application logic при этом не меняется. Меняется только adapter, выбранный запускаемым проектом или поверхностью модуля.

## Рекомендуемая Структура Проектов Модуля

Пример для `WebPrices`:

```text
Core.CPQ.WebPrices.Contract
Core.CPQ.WebPrices.Domain
Core.CPQ.WebPrices.Application
Core.CPQ.WebPrices.Infrastructure
Core.CPQ.WebPrices.RestApi
Core.CPQ.WebPrices.Worker
Core.CPQ.WebPrices.Jobs
```

Назначение:

- `Contract` — DTO, public commands/events, feature ids, public abstractions.
- `Domain` — доменная модель и правила.
- `Application` — use cases, CQRS handlers, ports. Не зависит от чужих `Application`.
- `Infrastructure` — database, repositories, external providers, adapters.
- `RestApi` — controllers/endpoints и `Add/Map` methods для REST surface.
- `Worker` — RabbitMQ consumers и worker-specific registrations.
- `Jobs` — Quartz/schedulers и job-specific registrations.

Для небольших модулей surface projects можно не выделять сразу физически, но публичные extension methods должны уже отражать эти границы.

## Startup Hooks

Ручные вызовы вида:

```csharp
await app.Services.UseCompanyService();
await app.Services.UseOrganizationAccessService();
await app.Services.UseAuthService();
```

лучше заменить на module startup hooks.

Вариант:

```csharp
public interface IModuleStartupTask
{
    int Order { get; }
    Task RunAsync(IServiceProvider services, CancellationToken ct);
}
```

Модуль регистрирует свои bootstrap задачи сам:

```csharp
services.AddModuleStartupTask<AdminCompanyInitializerTask>();
services.AddModuleStartupTask<AuthAdminIdentityInitializerTask>();
```

Host вызывает один общий метод:

```csharp
await app.Services.RunModuleStartupTasksAsync(app.Lifetime.ApplicationStopping);
```

Порядок должен быть явным, потому что admin identity зависит от company/membership bootstrap.

## Миграционный План

1. Ввести общие primitives:
   - module startup tasks;
   - helpers для required connection string/options validation;
   - conventions для `Add*/Map*` surfaces.

2. Начать с `WebPrices`, потому что проблема уже проявилась:
   - выделить `AddWebPricesFeatureCatalog()`;
   - переименовать текущий application-level registration во внутренний `AddWebPricesApplication()`;
   - сделать `AddWebPricesRestApi(configuration)`;
   - сделать `AddWebPricesWorkers(configuration)`;
   - сделать `AddWebPricesJobs(configuration)`.

3. Упростить `Core.CPQ.API.Host`:
   - заменить ручную цепочку WebPrices на `AddWebPricesRestApi(configuration)`;
   - endpoints/controllers маппить через `MapWebPricesRestApi()` или controller extension.

4. Упростить `Core.CPQ.Worker.Host`:
   - заменить ручную цепочку WebPrices на `AddWebPricesWorkers(configuration)` и `AddWebPricesJobs(configuration)`.

5. Упростить `Core.CPQ.Company.API.Host`:
   - использовать `AddWebPricesFeatureCatalog()`;
   - не ссылаться на `WebPrices.Application`.

6. Повторить подход для остальных модулей:
   - `Auth`;
   - `Company`;
   - `OrganizationAccess`;
   - `ProductConfigurator`;
   - `Support`.

7. Ввести правило архитектурных зависимостей:
   - `*.Application` не ссылается на `*.Application` другого модуля;
   - cross-module взаимодействие только через `*.Contract`, ports и adapters;
   - для спорных случаев добавлять tests/analyzers на запрещенные project references.

## Ожидаемый Результат

После миграции перенос части модуля между hosts должен быть механическим:

- удалить `services.AddWebPricesRestApi(configuration)` из монолита;
- добавить этот вызов в новый `Core.CPQ.WebPrices.API.Host`;
- сохранить application/infrastructure registration внутри модуля;
- заменить in-process adapters на REST/gRPC adapters только там, где модульная связанность действительно пересекает process boundary.

Это снижает риск DI-падений при декомпозиции, делает запускаемые проекты проще и заставляет межмодульные зависимости становиться явными.
