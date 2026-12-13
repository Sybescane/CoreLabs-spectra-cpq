using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplateStatuses;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Core.CPQ.ProductConfigurator.IntegrationTests.Services;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Handlers.EventTemplateStatus;

public sealed class EventTemplateStatusHandlerIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task Commands_and_query_manage_statuses_and_transitions()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        ProductConfiguratorServiceTestData.EventTemplateSeed seed;
        await using (var seedScope = Fixture.CreateAsyncScope())
        {
            seed = await ProductConfiguratorServiceTestData.SeedEventTemplateAsync(
                seedScope.ServiceProvider,
                companyId,
                membershipId);
        }

        var initialStatuses = await QueryAsync(
            new GetEventTemplateStatusesQuery(CurrentCompanyContext, seed.TemplateId));
        Assert.Equal(2, initialStatuses.Count);

        var reviewStatusId = await SendAsync(new AddEventTemplateStatusesCommand(
            CurrentCompanyContext,
            seed.TemplateId,
            "Review",
            "#3366FF",
            IsStarted: false,
            IsFinal: false));

        await SendAsync(new UpdateEventTemplateStatusCommand(
            CurrentCompanyContext,
            seed.TemplateId,
            reviewStatusId,
            "Approval",
            "#2255CC",
            IsStarted: false,
            IsFinal: false));

        await SendAsync(new AddEventTemplateStatusTransitionCommand(
            CurrentCompanyContext,
            seed.TemplateId,
            seed.DraftStatusId,
            reviewStatusId));

        var statusesWithTransition = await QueryAsync(
            new GetEventTemplateStatusesQuery(CurrentCompanyContext, seed.TemplateId));
        var draft = Assert.Single(statusesWithTransition, x => x.Id == seed.DraftStatusId);
        var approval = Assert.Single(statusesWithTransition, x => x.Id == reviewStatusId);
        Assert.Equal("Approval", approval.Name);
        Assert.Equal("#2255CC", approval.Color);
        Assert.Contains(reviewStatusId.ToString(), draft.Transitions);

        await SendAsync(new RemoveEventTemplateStatusTransitionCommand(
            CurrentCompanyContext,
            seed.TemplateId,
            seed.DraftStatusId,
            reviewStatusId));

        var statusesWithoutTransition = await QueryAsync(
            new GetEventTemplateStatusesQuery(CurrentCompanyContext, seed.TemplateId));
        draft = Assert.Single(statusesWithoutTransition, x => x.Id == seed.DraftStatusId);
        Assert.DoesNotContain(reviewStatusId.ToString(), draft.Transitions);

        await SendAsync(new DeleteEventTemplateStatusCommand(
            CurrentCompanyContext,
            seed.TemplateId,
            reviewStatusId));

        var finalStatuses = await QueryAsync(
            new GetEventTemplateStatusesQuery(CurrentCompanyContext, seed.TemplateId));
        Assert.DoesNotContain(finalStatuses, x => x.Id == reviewStatusId);
    }
}
