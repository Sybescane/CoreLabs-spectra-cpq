using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Models.Enums;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Handlers.EventTemplates;

public sealed class EventTemplateHandlerIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task Commands_and_queries_manage_event_template_and_fields()
    {
        var companyId = Guid.NewGuid();
        SetCurrentMember(companyId, Guid.NewGuid());

        var templateId = await SendAsync(new CreateEventTemplateCommand(
            CurrentRequestContext,
            "Installation event",
            "Initial description",
            [],
            []));

        var created = await QueryAsync(new GetEventTemplateQuery(CurrentCompanyContext, templateId));
        Assert.Equal(templateId.ToString(), created.Id);
        Assert.Equal("Installation event", created.Name);
        Assert.Equal("Initial description", created.Description);
        Assert.Equal(2, created.Statuses.Count);
        Assert.Contains(created.Statuses, x => x.IsStarted);
        Assert.Contains(created.Statuses, x => x.IsFinal);

        var templates = await QueryAsync(new GetAllEventTemplatesShortQuery(CurrentCompanyContext));
        var templateListItem = Assert.Single(templates, x => x.Id == templateId);
        Assert.Equal("Installation event", templateListItem.Name);
        Assert.Equal("Initial description", templateListItem.Description);
        Assert.Equal(2, templateListItem.Statuses.Count);
        Assert.NotEqual(default, templateListItem.Updated);

        await SendAsync(new UpdateEventTemplateCommand(
            CurrentRequestContext,
            templateId,
            "Updated event",
            "Updated description"));

        var updated = await QueryAsync(new GetEventTemplateQuery(CurrentCompanyContext, templateId));
        Assert.Equal("Updated event", updated.Name);
        Assert.Equal("Updated description", updated.Description);

        var field = await SendAsync(new AddEventTemplateFieldCommand(
            CurrentCompanyContext,
            templateId,
            FieldLogicalType.Text));

        await SendAsync(new UpdateEventTemplateFieldCommand(
            CurrentCompanyContext,
            templateId,
            field.Id,
            "customer_name",
            "Customer name",
            "Customer display name",
            true,
            field.Config));

        var fields = await QueryAsync(new GetEventTemplateFieldsQuery(CurrentCompanyContext, templateId));
        var updatedField = Assert.Single(fields);
        Assert.Equal(field.Id, updatedField.Id);
        Assert.Equal("customer_name", updatedField.Key);
        Assert.Equal("Customer name", updatedField.Name);
        Assert.True(updatedField.IsRequired);

        await SendAsync(new DeleteEventTemplateFieldCommand(CurrentCompanyContext, templateId, field.Id));
        Assert.Empty(await QueryAsync(new GetEventTemplateFieldsQuery(CurrentCompanyContext, templateId)));

        await SendAsync(new DeleteEventTemplateCommand(CurrentCompanyContext, templateId));
        await Assert.ThrowsAsync<NotFoundException>(() =>
            QueryAsync(new GetEventTemplateQuery(CurrentCompanyContext, templateId)));
    }

    [Fact]
    public async Task Query_does_not_return_template_from_another_company()
    {
        var ownerCompanyId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, Guid.NewGuid());

        var templateId = await SendAsync(new CreateEventTemplateCommand(
            CurrentRequestContext,
            "Private event",
            null,
            [],
            []));

        SetCurrentMember(Guid.NewGuid(), Guid.NewGuid());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            QueryAsync(new GetEventTemplateQuery(CurrentCompanyContext, templateId)));
    }
}
