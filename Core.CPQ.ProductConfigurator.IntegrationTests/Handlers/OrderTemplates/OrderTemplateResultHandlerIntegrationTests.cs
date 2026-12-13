using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Contract.Errors;
using Core.CPQ.ProductConfigurator.Contract.Models;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplates;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Core.CPQ.ProductConfigurator.IntegrationTests.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Handlers.OrderTemplates;

public sealed class OrderTemplateResultHandlerIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task GetOrderTemplate_returns_failure_for_missing_template()
    {
        var companyId = Guid.NewGuid();
        SetCurrentMember(companyId, Guid.NewGuid());

        var result = await QueryAsync(new GetOrderTemplateQuery(
            CurrentCompanyContext,
            Guid.NewGuid()));

        var error = Assert.IsType<OrderTemplateNotFoundError>(result.Value);
        Assert.Equal("order_templates.not_found", error.Code);
    }

    [Fact]
    public async Task GetOrderTemplate_returns_failure_for_another_company_template()
    {
        var ownerCompanyId = Guid.NewGuid();
        var intruderCompanyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, membershipId);

        var seed = await SeedTemplateAsync(ownerCompanyId, membershipId);

        SetCurrentMember(intruderCompanyId, Guid.NewGuid());

        var result = await QueryAsync(new GetOrderTemplateQuery(
            CurrentCompanyContext,
            seed.TemplateId));

        var error = Assert.IsType<OrderTemplateAccessForbiddenError>(result.Value);
        Assert.Equal("order_templates.access_forbidden", error.Code);
    }

    [Fact]
    public async Task AddOrderTemplateField_returns_created_field()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var seed = await SeedTemplateAsync(companyId, membershipId);

        var result = await SendAsync(new AddOrderTemplateFieldCommand(
            CurrentCompanyContext,
            seed.TemplateId,
            seed.FormId,
            "Text"));

        var field = Assert.IsType<FieldDefinitionDto>(result.Value);
        Assert.NotEqual(Guid.Empty, field.Id);
    }

    [Fact]
    public async Task AddOrderTemplateField_returns_failure_for_unknown_type()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var seed = await SeedTemplateAsync(companyId, membershipId);

        var result = await SendAsync(new AddOrderTemplateFieldCommand(
            CurrentCompanyContext,
            seed.TemplateId,
            seed.FormId,
            "Unknown"));

        var error = Assert.IsType<UnknownOrderTemplateFieldTypeError>(result.Value);
        Assert.Equal("order_template_fields.type_unknown", error.Code);
    }

    private async Task<ProductConfiguratorServiceTestData.TemplateSeed> SeedTemplateAsync(
        Guid companyId,
        Guid membershipId)
    {
        await using var scope = Fixture.CreateAsyncScope();

        return await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
            scope.ServiceProvider,
            companyId,
            membershipId);
    }
}
