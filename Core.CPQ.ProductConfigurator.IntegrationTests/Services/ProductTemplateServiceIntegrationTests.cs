using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Errors;
using Core.CPQ.ProductConfigurator.Contract.Models.Enums;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Services;

public sealed class ProductTemplateServiceIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
    {
        [Fact]
        public async Task GetTemplateAsync_returns_failure_for_missing_template()
        {
            var companyId = Guid.NewGuid();
            var membershipId = Guid.NewGuid();
            SetCurrentMember(companyId, membershipId);

            await using var scope = Fixture.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<IProductTemplateService>();

            var result = await service.GetTemplateAsync(
                CurrentCompanyContext,
                Guid.NewGuid(),
                CancellationToken.None);

            var error = Assert.IsType<ProductTemplateNotFoundError>(result.Value);
            Assert.Equal("product_templates.not_found", error.Code);
        }

        [Fact]
        public async Task AddFieldAsync_returns_failure_for_missing_template()
        {
            var companyId = Guid.NewGuid();
            var membershipId = Guid.NewGuid();
            SetCurrentMember(companyId, membershipId);

            await using var scope = Fixture.CreateAsyncScope();
            var service = scope.ServiceProvider.GetRequiredService<IProductTemplateService>();

            var result = await service.AddFieldAsync(
                CurrentCompanyContext,
                Guid.NewGuid(),
                new CreateProductFieldRequest
                {
                    LogicalType = FieldLogicalType.Text
                },
                CancellationToken.None);

            var error = Assert.IsType<ProductTemplateNotFoundError>(result.Value);
            Assert.Equal("product_templates.not_found", error.Code);
        }

    [Fact]
    public async Task UpdateFieldAsync_updates_product_template_field_without_tracking_conflict()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var (templateId, fieldId) = await SeedProductTemplateWithTextFieldAsync(companyId);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<IProductTemplateService>();

            await service.UpdateFieldAsync(
                CurrentCompanyContext,
                templateId,
                fieldId,
                new UpdateProductFieldRequest
                {
                    Key = "updated_name",
                    Name = "Updated name",
                    Description = "Updated description",
                    IsRequired = true,
                    Config = new TextFieldConfig
                    {
                        DefaultValue = "Default value",
                        MinLength = 2,
                        MaxLength = 100,
                        Placeholder = "Name"
                    }
                },
                CancellationToken.None);
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var templateRepository = scope.ServiceProvider.GetRequiredService<IProductTemplateRepository>();
            var template = await templateRepository.GetFull(templateId, CancellationToken.None);
            var field = template?.Fields.SingleOrDefault(x => x.Id == fieldId);

            Assert.NotNull(field);
            Assert.Equal("updated_name", field.Key);
            Assert.Equal("Updated name", field.Name);
            Assert.Equal("Updated description", field.Description);
            Assert.True(field.IsRequired);

            var config = Assert.IsType<TextFieldConfig>(field.Config);
            Assert.Equal("Default value", config.DefaultValue);
            Assert.Equal(2, config.MinLength);
            Assert.Equal(100, config.MaxLength);
            Assert.Equal("Name", config.Placeholder);
        }
    }

    private async Task<(Guid TemplateId, Guid FieldId)> SeedProductTemplateWithTextFieldAsync(Guid companyId)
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
            $"field_{Guid.NewGuid():N}",
            "Field",
            description: null,
            isRequired: false,
            config: new TextFieldConfig
            {
                DefaultValue = "Initial value",
                MinLength = 1,
                MaxLength = 50
            },
            order: 0);

        await templateRepository.AddFieldAsync(template.Id, productField);
        await unitOfWork.SaveChangesAsync();

        return (template.Id, productField.Id);
    }
}
