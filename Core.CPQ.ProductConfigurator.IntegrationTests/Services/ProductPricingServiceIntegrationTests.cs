using Core.CPQ.Framework.Results;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Errors;
using Core.CPQ.ProductConfigurator.Contract.Models.Enums;
using Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Services;

public sealed class ProductPricingServiceIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task UpdatePricingAsync_accepts_formula_with_product_template_field_variable()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var (templateId, _) = await SeedProductTemplateWithLengthFieldAsync(companyId);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IProductPricingService>();

            var result = await service.UpdatePricingAsync(
                templateId,
                new UpdateProductPricingRequest(
                    PricingModeRequest.Formula,
                    BasePrice: 100,
                    UnitPriceFormula: "basePrice * length",
                    UnitOptions: []),
                CancellationToken.None);

            Assert.IsType<Success>(result.Value);
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var templateRepository = scope.ServiceProvider.GetRequiredService<IProductTemplateRepository>();
            var service = scope.ServiceProvider.GetRequiredService<IProductPricingService>();

            var template = await templateRepository.GetFull(templateId, CancellationToken.None);
            var variables = await service.GetPricingVariables(templateId, CancellationToken.None);

            Assert.NotNull(template);
            Assert.Equal(PricingMode.Formula, template.Pricing.PricingMode);
            Assert.Equal(100, template.Pricing.BasePrice);
            Assert.Equal("basePrice * length", template.Pricing.UnitPriceFormula);
            Assert.Contains(variables, x => x.Key == "length" && x.Label == "Длина");
        }
    }

    [Fact]
    public async Task UpdatePricingAsync_returns_failure_for_unknown_formula_variable()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var (templateId, _) = await SeedProductTemplateWithLengthFieldAsync(companyId);

        await using var scope = Fixture.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IProductPricingService>();

        var result = await service.UpdatePricingAsync(
            templateId,
            new UpdateProductPricingRequest(
                PricingModeRequest.Formula,
                BasePrice: 100,
                UnitPriceFormula: "missingVar * 2",
                UnitOptions: []),
            CancellationToken.None);

        var error = Assert.IsType<InvalidPricingFormulaError>(result.Value);
        Assert.Equal("product_pricing.formula_invalid", error.Code);
    }

    [Fact]
    public async Task UpdatePricingAsync_returns_not_found_failure_for_missing_template()
    {
        await using var scope = Fixture.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<IProductPricingService>();
        var missingTemplateId = Guid.NewGuid();

        var result = await service.UpdatePricingAsync(
            missingTemplateId,
            new UpdateProductPricingRequest(
                PricingModeRequest.Simple,
                BasePrice: 100,
                UnitPriceFormula: null,
                UnitOptions: []),
            CancellationToken.None);

        var error = Assert.IsType<ProductPricingTemplateNotFoundError>(result.Value);
        Assert.Equal("product_templates.not_found", error.Code);
    }

    private async Task<(Guid TemplateId, Guid FieldId)> SeedProductTemplateWithLengthFieldAsync(Guid companyId)
    {
        await using var scope = Fixture.CreateAsyncScope();

        var categoryRepository = scope.ServiceProvider.GetRequiredService<IProductCategoryRepository>();
        var templateRepository = scope.ServiceProvider.GetRequiredService<IProductTemplateRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

        var category = ProductCategory.Create(companyId, $"Category {Guid.NewGuid():N}");
        await categoryRepository.AddAsync(category);

        var template = ProductTemplate.Create(companyId, category.Id, []);
        template.Rename($"Template {Guid.NewGuid():N}");

        await templateRepository.AddAsync(template);
        await unitOfWork.SaveChangesAsync();

        var productField = FieldDefinition.Create(
            "length",
            "Длина",
            description: null,
            isRequired: false,
            config: new NumberFieldConfig
            {
                MinValue = 0,
                MaxValue = 10,
                Unit = "м"
            },
            order: 0);

        await templateRepository.AddFieldAsync(template.Id, productField);
        await unitOfWork.SaveChangesAsync();

        return (template.Id, productField.Id);
    }
}
