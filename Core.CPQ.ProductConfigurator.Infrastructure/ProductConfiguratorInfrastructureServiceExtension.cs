using Core.CPQ.Framework.EfCore;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Infrastructure.Reports.CommercialOffers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.Infrastructure;

public static class ProductConfiguratorInfrastructureServiceExtension
{
    public static IServiceCollection AddProductConfiguratorInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ProductConfiguratorDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(typeof(ProductConfiguratorDbContext).Assembly.FullName));
        });

        services.AddScoped<IProductConfiguratorUnitOfWork, ProductConfiguratorUnitOfWork>();
        services.AddDbMigrator<ProductConfiguratorDbContext>();
        services.RegisterRepositories();
        services.RegisterReports();

        return services;
    }

    private static IServiceCollection RegisterRepositories(this IServiceCollection services)
    {
        services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
        services.AddScoped<IOrderCommentRepository, OrderCommentRepository>();
        services.AddScoped<IOrderStatusRepository, OrderStatusRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductPriceSnapshotRepository, ProductPriceSnapshotRepository>();
        services.AddScoped<IFieldValueRepository, FieldValueRepository>();
        services.AddScoped<IOrderVariantRepository, OrderVariantRepository>();
        services.AddScoped<IProductTemplateRepository, ProductTemplateRepository>();
        services.AddScoped<IProductDependencyRuleRepository, ProductDependencyRuleRepository>();
        services.AddScoped<IOrderTemplateRepository, OrderTemplateRepository>();
        services.AddScoped<IEventTemplateRepository, EventTemplateRepository>();
        services.AddScoped<IEventStatusRepository, EventStatusRepository>();
        services.AddScoped<IEventRepository, EventRepository>();

        return services;
    }

    private static IServiceCollection RegisterReports(this IServiceCollection services)
    {
        services.AddScoped<ICommercialOfferTemplateCatalog, CommercialOfferTemplateCatalog>();
        services.AddScoped<ICommercialOfferHtmlRenderer, ScribanCommercialOfferHtmlRenderer>();
        services.AddScoped<IPdfRenderer, PlaywrightPdfRenderer>();

        return services;
    }
}
