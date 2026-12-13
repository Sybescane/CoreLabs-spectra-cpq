using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Application.Services.Products;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Services;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Services;

public sealed class ProductPriceSnapshotServiceIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task AddProduct_creates_active_price_snapshot_and_product_response_uses_snapshot_price()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var setup = await CreateOrderWithProductTemplateAsync(
            companyId,
            membershipId,
            new ProductPricing(
                basePrice: 125,
                unitPriceFormula: null,
                pricingMode: PricingMode.Simple));

        Guid productId;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

            productId = await productService.AddProduct(
                CurrentRequestContext,
                setup.OrderId,
                setup.VariantId,
                new AddProductRequest { ProductTemplateId = setup.ProductTemplateId });
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

            var active = await snapshotService.GetActiveAsync(CurrentCompanyContext, productId);
            var product = await productService.GetProductById(CurrentCompanyContext, productId);

            Assert.Equal(productId, active.ProductId);
            Assert.Equal(setup.ProductTemplateId, active.ProductTemplateId);
            Assert.Equal("Active", active.Status);
            Assert.Equal("CatalogFixedPrice", active.CalculatedSourceType);
            Assert.Equal("CatalogFixedPrice", active.SelectedSourceType);
            Assert.Equal(125, active.CalculatedUnitPrice);
            Assert.Equal(125, active.CalculatedTotalPrice);
            Assert.Equal(125, active.FinalUnitPrice);
            Assert.Equal(125, active.FinalTotalPrice);

            Assert.True(product.Price.IsSnapshot);
            Assert.Equal(active.Id, product.Price.SnapshotId);
            Assert.Equal(125, product.Price.UnitPrice);
            Assert.Equal(125, product.Price.TotalPrice);
            Assert.Equal("Active", product.Price.SnapshotStatus);
        }
    }

    [Fact]
    public async Task CreateManualAsync_supersedes_active_snapshot_and_product_response_uses_manual_price()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var setup = await CreateOrderWithProductTemplateAsync(
            companyId,
            membershipId,
            new ProductPricing(
                basePrice: 100,
                unitPriceFormula: null,
                pricingMode: PricingMode.Simple));

        var productId = await AddProductAsync(setup);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();

            await snapshotService.CreateManualAsync(
                CurrentRequestContext,
                productId,
                new CreateManualPriceSnapshotRequest
                {
                    UnitPrice = 80,
                    Reason = "Manager discount",
                    SourceName = "Manual"
                });
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

            var history = await snapshotService.GetHistoryAsync(CurrentCompanyContext, productId);
            var active = Assert.Single(history, x => x.Status == "Active");
            var old = Assert.Single(history, x => x.Status == "Superseded");
            var product = await productService.GetProductById(CurrentCompanyContext, productId);

            Assert.True(active.IsManualOverride);
            Assert.Equal("ManualOverride", active.SelectedSourceType);
            Assert.Equal(80, active.FinalUnitPrice);
            Assert.Equal(80, active.FinalTotalPrice);
            Assert.Equal("Manager discount", active.OverrideReason);
            Assert.Equal("CatalogFixedPrice", old.SelectedSourceType);
            Assert.NotNull(old.SupersededAt);
            Assert.Equal(membershipId, old.SupersededBy);

            Assert.True(product.Price.IsSnapshot);
            Assert.True(product.Price.IsManualOverride);
            Assert.Equal(active.Id, product.Price.SnapshotId);
            Assert.Equal(80, product.Price.UnitPrice);
            Assert.Equal(80, product.Price.TotalPrice);
            Assert.Equal("ManualOverride", product.Price.SourceType);
        }
    }

    [Fact]
    public async Task RecalculateAsync_supersedes_previous_snapshot_and_uses_current_template_price()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var setup = await CreateOrderWithProductTemplateAsync(
            companyId,
            membershipId,
            new ProductPricing(
                basePrice: 100,
                unitPriceFormula: null,
                pricingMode: PricingMode.Simple));

        var productId = await AddProductAsync(setup);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();

            await snapshotService.CreateManualAsync(
                CurrentRequestContext,
                productId,
                new CreateManualPriceSnapshotRequest
                {
                    UnitPrice = 80,
                    Reason = "Temporary discount"
                });
        }

        await UpdateTemplatePricingAsync(
            setup.ProductTemplateId,
            new ProductPricing(
                basePrice: 120,
                unitPriceFormula: null,
                pricingMode: PricingMode.Simple));

        ProductPriceSnapshotResponse recalculated;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();

            recalculated = await snapshotService.RecalculateAsync(CurrentRequestContext, productId);
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

            var history = await snapshotService.GetHistoryAsync(CurrentCompanyContext, productId);
            var product = await productService.GetProductById(CurrentCompanyContext, productId);

            Assert.Equal(3, history.Count);
            Assert.Equal(recalculated.Id, Assert.Single(history, x => x.Status == "Active").Id);
            Assert.Equal(2, history.Count(x => x.Status == "Superseded"));
            Assert.False(recalculated.IsManualOverride);
            Assert.Equal("CatalogFixedPrice", recalculated.SelectedSourceType);
            Assert.Equal(120, recalculated.FinalUnitPrice);
            Assert.Equal(120, recalculated.FinalTotalPrice);

            Assert.Equal(recalculated.Id, product.Price.SnapshotId);
            Assert.Equal(120, product.Price.UnitPrice);
            Assert.Equal(120, product.Price.TotalPrice);
            Assert.Equal("CatalogFixedPrice", product.Price.SourceType);
        }
    }

    [Fact]
    public async Task UpdateQuantity_marks_active_snapshot_stale_and_recalculate_updates_total()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var setup = await CreateOrderWithProductTemplateAsync(
            companyId,
            membershipId,
            new ProductPricing(
                basePrice: 100,
                unitPriceFormula: null,
                pricingMode: PricingMode.Simple));

        var productId = await AddProductAsync(setup);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

            await productService.UpdateQuantity(CurrentRequestContext, productId, 3);
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

            var stale = await snapshotService.GetActiveAsync(CurrentCompanyContext, productId);
            var product = await productService.GetProductById(CurrentCompanyContext, productId);

            Assert.Equal("Stale", stale.Status);
            Assert.Equal("Stale", product.Price.SnapshotStatus);
            Assert.Equal("Цена требует пересчёта.", product.Price.Message);
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();

            var recalculated = await snapshotService.RecalculateAsync(CurrentRequestContext, productId);

            Assert.Equal("Active", recalculated.Status);
            Assert.Equal(3, recalculated.Quantity);
            Assert.Equal(100, recalculated.FinalUnitPrice);
            Assert.Equal(300, recalculated.FinalTotalPrice);
        }
    }

    [Fact]
    public async Task UpdateProductField_marks_snapshot_stale_and_recalculate_uses_formula_with_new_value()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var setup = await CreateOrderWithProductTemplateAsync(
            companyId,
            membershipId,
            new ProductPricing(
                basePrice: 100,
                unitPriceFormula: "basePrice + length",
                pricingMode: PricingMode.Formula),
            field: new ProductFieldSeed(
                Key: "length",
                Name: "Length",
                Config: new NumberFieldConfig { DefaultValue = 10 }));

        var productId = await AddProductAsync(setup);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

            var initialProduct = await productService.GetProductById(CurrentCompanyContext, productId);
            Assert.Equal(110, initialProduct.Price.UnitPrice);

            await productService.UpdateField(CurrentRequestContext, productId, setup.FieldId!.Value, 20);
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var snapshotService = scope.ServiceProvider.GetRequiredService<IProductPriceSnapshotService>();

            var stale = await snapshotService.GetActiveAsync(CurrentCompanyContext, productId);
            Assert.Equal("Stale", stale.Status);

            var recalculated = await snapshotService.RecalculateAsync(CurrentRequestContext, productId);
            Assert.Equal("Active", recalculated.Status);
            Assert.Equal("FormulaCalculated", recalculated.SelectedSourceType);
            Assert.Equal(120, recalculated.FinalUnitPrice);
            Assert.Equal(120, recalculated.FinalTotalPrice);
        }
    }

    private async Task<ProductScenarioSetup> CreateOrderWithProductTemplateAsync(
        Guid companyId,
        Guid membershipId,
        ProductPricing pricing,
        ProductFieldSeed? field = null)
    {
        ProductConfiguratorServiceTestData.TemplateSeed orderTemplateSeed;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            orderTemplateSeed = await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
                scope.ServiceProvider,
                companyId,
                membershipId);
        }

        Guid orderId;
        Guid variantId;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();

            orderId = await SendAsync(new CreateOrderCommand(
                CurrentRequestContext,
                new CreateOrderRequest(orderTemplateSeed.TemplateId)));
            variantId = await db.Set<OrderVariantEntity>()
                .Where(x => x.OrderId == orderId)
                .Select(x => x.Id)
                .SingleAsync();
        }

        var productTemplateSeed = await SeedProductTemplateAsync(companyId, pricing, field);

        return new ProductScenarioSetup(
            orderId,
            variantId,
            productTemplateSeed.ProductTemplateId,
            productTemplateSeed.FieldId);
    }

    private async Task<ProductTemplateSeed> SeedProductTemplateAsync(
        Guid companyId,
        ProductPricing pricing,
        ProductFieldSeed? field)
    {
        await using var scope = Fixture.CreateAsyncScope();

        var categoryRepository = scope.ServiceProvider.GetRequiredService<IProductCategoryRepository>();
        var templateRepository = scope.ServiceProvider.GetRequiredService<IProductTemplateRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

        var category = ProductCategory.Create(companyId, $"Lighting {Guid.NewGuid():N}");
        await categoryRepository.AddAsync(category);

        var template = ProductTemplate.Create(companyId, category.Id, []);
        template.Rename($"Garland {Guid.NewGuid():N}");

        await templateRepository.AddAsync(template);
        await unitOfWork.SaveChangesAsync();

        await templateRepository.UpdatePricingAsync(template.Id, pricing);

        Guid? fieldId = null;

        if (field is not null)
        {
            var productField = FieldDefinition.Create(
                field.Key,
                field.Name,
                description: null,
                isRequired: false,
                config: field.Config,
                order: 0);

            await templateRepository.AddFieldAsync(template.Id, productField);
            fieldId = productField.Id;
        }

        await unitOfWork.SaveChangesAsync();

        return new ProductTemplateSeed(template.Id, fieldId);
    }

    private async Task<Guid> AddProductAsync(ProductScenarioSetup setup)
    {
        await using var scope = Fixture.CreateAsyncScope();
        var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

        return await productService.AddProduct(
            CurrentRequestContext,
            setup.OrderId,
            setup.VariantId,
            new AddProductRequest { ProductTemplateId = setup.ProductTemplateId });
    }

    private async Task UpdateTemplatePricingAsync(
        Guid productTemplateId,
        ProductPricing pricing)
    {
        await using var scope = Fixture.CreateAsyncScope();
        var templateRepository = scope.ServiceProvider.GetRequiredService<IProductTemplateRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

        await templateRepository.UpdatePricingAsync(productTemplateId, pricing);
        await unitOfWork.SaveChangesAsync();
    }

    private sealed record ProductScenarioSetup(
        Guid OrderId,
        Guid VariantId,
        Guid ProductTemplateId,
        Guid? FieldId);

    private sealed record ProductTemplateSeed(
        Guid ProductTemplateId,
        Guid? FieldId);

    private sealed record ProductFieldSeed(
        string Key,
        string Name,
        FieldConfig Config);
}
