using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Database;

public sealed class ProductConfiguratorDbContextTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task Field_definition_base_is_not_mapped_as_a_relational_entity()
    {
        await using var scope = Fixture.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();

        Assert.Null(db.Model.FindEntityType(typeof(FieldDefinitionEntity)));
        Assert.Equal(
            "order_form_fields",
            db.Model.FindEntityType(typeof(OrderFormFieldEntity))!.GetTableName());
        Assert.Equal(
            "event_template_fields",
            db.Model.FindEntityType(typeof(EventTemplateFieldEntity))!.GetTableName());
        Assert.Equal(
            "product_template_fields",
            db.Model.FindEntityType(typeof(ProductTemplateFieldEntity))!.GetTableName());
    }

    [Fact]
    public async Task Migrations_create_product_configurator_schema()
    {
        await using var scope = Fixture.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();

        var pendingMigrations = await db.Database.GetPendingMigrationsAsync();
        var tables = await db.Database
            .SqlQueryRaw<string>(
                """
                SELECT tablename
                FROM pg_tables
                WHERE schemaname = 'public'
                """)
            .ToListAsync();

        Assert.Empty(pendingMigrations);
        Assert.Contains("order_templates", tables);
        Assert.Contains("order_statuses", tables);
        Assert.Contains("order_status_transitions", tables);
        Assert.Contains("product_templates", tables);
    }
}
