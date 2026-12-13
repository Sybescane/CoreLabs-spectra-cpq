using CoreLabs.Cqrs;
using Core.CPQ.Framework.Common.Time;
using Core.CPQ.Framework.Features;
using Core.CPQ.WebPrices.Application.Handlers;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Services;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Application.PriceSearch.Strategies;
using Core.CPQ.WebPrices.Contract;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Contract.Queries;
using Core.CPQ.WebPrices.Contract.Responses;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.WebPrices.Application;

/// <summary>
/// Методы расширения для регистрации application-сервисов WebPrices.
/// </summary>
public static class WebPricesServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет web prices module.
    /// </summary>
    public static IServiceCollection AddWebPricesModule(
        this IServiceCollection services,
        Action<WebPriceSearchProcessingOptions>? configureSearchProcessing = null,
        Action<WebPricesMetricsOptions>? configureMetrics = null,
        Action<WebPriceSourcePriorityOptions>? configureSourcePriorities = null)
    {
        services.AddCoreClock();
        services.AddSystemFeatureProvider<WebPricesFeatureProvider>();
        services.AddOptions<WebPriceSearchProcessingOptions>();
        if (configureSearchProcessing is not null)
            services.Configure(configureSearchProcessing);
        services.AddOptions<WebPricesMetricsOptions>();
        if (configureMetrics is not null)
            services.Configure(configureMetrics);
        services.AddOptions<WebPriceSourcePriorityOptions>();
        if (configureSourcePriorities is not null)
            services.Configure(configureSourcePriorities);

        services.AddScoped<IWebPricesFeatureGuard, WebPricesFeatureGuard>();
        services.AddSingleton<IWebPricesMetrics, WebPricesMetrics>();
        services.AddScoped<IWebPriceSearchModeResolver, WebPriceSearchModeResolver>();
        services.AddScoped<IWebPriceLinksReadyPublisher, WebPriceLinksReadyPublisher>();
        services.AddSingleton<IPriceMeasurementConverter, LengthPriceMeasurementConverter>();
        services.AddSingleton<PriceMeasurementConverterRegistry>();
        services.AddScoped<IWebPriceTargetUnitResolver, DefaultWebPriceTargetUnitResolver>();
        services.AddScoped<IWebPriceSourcePriorityResolver, DefaultWebPriceSourcePriorityResolver>();
        services.AddSingleton<IDeferredWebSearchSubmitThrottle, DeferredWebSearchSubmitThrottle>();
        services.AddScoped<IWebPriceQueryResultProcessingStrategyResolver, WebPriceQueryResultProcessingStrategyResolver>();
        services.AddScoped<IWebPriceQueryResultProcessingStrategy, SyncWebPriceJobProcessingStrategy>();
        services.AddScoped<IWebPriceQueryResultProcessingStrategy, DeferredWebPriceJobProcessingStrategy>();
        services.AddCommandHandler<SubmitWebPriceJobCommand, Guid, SubmitWebPriceJobCommandHandler>();
        services.AddCommandHandler<ExtractWebPriceJobItemsCommand, ExtractWebPriceJobItemsCommandHandler>();
        services.AddCommandHandler<ProcessWebPriceQueryResultCommand, ProcessWebPriceQueryResultCommandHandler>();
        services.AddCommandHandler<PollWebPriceQueryResultCommand, PollWebPriceQueryResultCommandHandler>();
        services.AddCommandHandler<ExtractWebPriceQueryLinksCommand, ExtractWebPriceQueryLinksCommandHandler>();
        services.AddCommandHandler<FinalizeWebPriceJobCommand, FinalizeWebPriceJobCommandHandler>();
        services.AddCommandHandler<ResumeWebPriceJobCommand, ResumeWebPriceJobCommandHandler>();
        services.AddCommandHandler<CancelWebPriceJobCommand, CancelWebPriceJobCommandHandler>();
        services.AddQueryHandler<GetWebPriceJobsQuery, IReadOnlyCollection<WebPriceJobShortResponse>, GetWebPriceJobsQueryHandler>();
        services.AddQueryHandler<GetWebPriceJobQuery, WebPriceJobResponse, GetWebPriceJobQueryHandler>();
        services.AddQueryHandler<GetWebPriceJobResultQuery, WebPriceJobResultResponse, GetWebPriceJobResultQueryHandler>();
        services.AddQueryHandler<GetWebPriceJobSourceQuery, WebPriceJobSourceResponse, GetWebPriceJobSourceQueryHandler>();

        return services;
    }
}
