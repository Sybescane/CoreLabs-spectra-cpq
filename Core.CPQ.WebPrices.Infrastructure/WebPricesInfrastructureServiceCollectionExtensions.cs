using Core.CPQ.Framework.EfCore;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Infrastructure.Excel;
using Core.CPQ.WebPrices.Infrastructure.PageExtraction;
using Core.CPQ.WebPrices.Infrastructure.Persistence;
using Core.CPQ.WebPrices.Infrastructure.Persistence.Outbox;
using Core.CPQ.WebPrices.Infrastructure.Persistence.Repositories;
using Core.CPQ.WebPrices.Infrastructure.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.WebPrices.Infrastructure;

/// <summary>
/// Методы расширения для регистрации инфраструктуры WebPrices в DI container.
/// </summary>
public static class WebPricesInfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет web prices infrastructure.
    /// </summary>
    public static IServiceCollection AddWebPricesInfrastructure(
        this IServiceCollection services,
        string connectionString,
        Action<YandexSearchOptions>? configureYandexSearch = null)
    {
        services.AddDbContext<WebPricesDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(typeof(WebPricesDbContext).Assembly.FullName));
        });
        services.AddDbMigrator<WebPricesDbContext>();
        services.AddScoped<IWebPricesUnitOfWork, WebPricesUnitOfWork>();
        services.AddScoped<IWebPriceJobRepository, WebPriceJobRepository>();
        services.AddScoped<IWebPriceQueryResultRepository, WebPriceQueryResultRepository>();
        services.AddScoped<IWebPricesOutbox, EfWebPricesOutbox>();
        services.AddScoped<IWebPricesOutboxPublisherRepository, EfWebPricesOutboxPublisherRepository>();

        services.AddOptions<YandexSearchOptions>();
        if (configureYandexSearch is not null)
            services.Configure(configureYandexSearch);

        services.AddScoped<IWebPriceProductReader, ClosedXmlWebPriceProductReader>();
        services.AddScoped<IWebPriceResultWriter, ClosedXmlWebPriceResultWriter>();
        services
            .AddHttpClient<IWebSearchProvider, YandexSearchProvider>();
        services
            .AddHttpClient<IDeferredWebSearchProvider, YandexSearchProvider>();

        services
            .AddHttpClient<IWebPagePriceExtractor, HttpWebPagePriceExtractor>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(20);
                client.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/125.0 Safari/537.36");
            });

        return services;
    }
}
