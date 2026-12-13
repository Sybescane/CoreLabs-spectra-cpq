using Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence;

public class ProductConfiguratorDbContext(DbContextOptions<ProductConfiguratorDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new ProductCategoryConfiguration());
        builder.ApplyConfiguration(new OrderCommentConfiguration());
        builder.ApplyConfiguration(new OrderStatusConfiguration());
        builder.ApplyConfiguration(new OrderStatusTransitionConfiguration());
        builder.ApplyConfiguration(new OrderConfiguration());
        builder.ApplyConfiguration(new FieldValueConfiguration());
        builder.ApplyConfiguration(new ProductConfiguration());
        builder.ApplyConfiguration(new ProductPriceSnapshotConfiguration());
        builder.ApplyConfiguration(new ProductTemplateConfiguration());
        builder.ApplyConfiguration(new ProductTemplateFieldConfiguration());
        builder.ApplyConfiguration(new OrderFormConfiguration());
        builder.ApplyConfiguration(new OrderFormFieldConfiguration());
        builder.ApplyConfiguration(new ProductDependencyRuleConfiguration());
        builder.ApplyConfiguration(new OrderTemplateConfiguration());
        builder.ApplyConfiguration(new OrderVariantConfiguration());
        builder.ApplyConfiguration(new EventTemplateConfiguration());
        builder.ApplyConfiguration(new EventTemplateFieldConfiguration());
        builder.ApplyConfiguration(new EventStatusConfiguration());
        builder.ApplyConfiguration(new EventStatusTransitionConfiguration());
        builder.ApplyConfiguration(new EventConfiguration());

        base.OnModelCreating(builder);
    }
}
