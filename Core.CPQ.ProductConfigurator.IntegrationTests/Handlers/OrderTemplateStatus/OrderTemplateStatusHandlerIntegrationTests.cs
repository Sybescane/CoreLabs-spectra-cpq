using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Core.CPQ.ProductConfigurator.IntegrationTests.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Handlers.OrderTemplateStatus;

public sealed class OrderTemplateStatusHandlerIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task GetStatuses_returns_default_workflow_with_transition()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var seed = await SeedTemplateAsync(companyId, membershipId);

        var statuses = await QueryAsync(new GetOrderTemplateStatusesQuery(CurrentCompanyContext, seed.TemplateId));

        Assert.Equal(2, statuses.Count);
        var draft = Assert.Single(statuses, x => x.IsStarted);
        var completed = Assert.Single(statuses, x => x.IsFinal);
        Assert.Equal(seed.DraftStatusId, draft.Id);
        Assert.Equal(seed.CompletedStatusId, completed.Id);
        Assert.Equal([seed.CompletedStatusId.ToString()], draft.Transitions);
    }

    [Fact]
    public async Task AddStatus_persists_custom_status_and_rejects_duplicate_name_ignoring_case()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var seed = await SeedTemplateAsync(companyId, membershipId);

        var statusId = await SendAsync(new AddOrderTemplateStatusCommand(
            CurrentCompanyContext,
            seed.TemplateId,
            new CreateOrderTemplateStatusDto
            {
                Name = "Review",
                Color = OrderStatusColors.Blue
            }));

        var statuses = await QueryAsync(new GetOrderTemplateStatusesQuery(CurrentCompanyContext, seed.TemplateId));
        Assert.Contains(statuses, x =>
            x.Id == statusId &&
            x.Name == "Review" &&
            x.Color == OrderStatusColors.Blue);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            SendAsync(new AddOrderTemplateStatusCommand(
                CurrentCompanyContext,
                seed.TemplateId,
                new CreateOrderTemplateStatusDto
                {
                    Name = "review",
                    Color = OrderStatusColors.Yellow
                })));

        Assert.Equal("Статус 'review' уже существует", ex.Message);
    }

    [Fact]
    public async Task AddStatus_rejects_second_started_status()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var seed = await SeedTemplateAsync(companyId, membershipId);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            SendAsync(new AddOrderTemplateStatusCommand(
                CurrentCompanyContext,
                seed.TemplateId,
                new CreateOrderTemplateStatusDto
                {
                    Name = "New started",
                    Color = OrderStatusColors.Purple,
                    IsStarted = true
                })));

        Assert.Equal("Стартовый статус уже существует", ex.Message);
    }

    [Fact]
    public async Task UpdateStatus_persists_changes_and_rejects_second_started_status()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var seed = await SeedTemplateAsync(companyId, membershipId);

        Guid reviewStatusId;
        await using (var scope = Fixture.CreateAsyncScope())
        {
            reviewStatusId = await ProductConfiguratorServiceTestData.AddStatusAsync(
                scope.ServiceProvider,
                seed.TemplateId,
                companyId,
                "Review");
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            await SendAsync(new UpdateOrderTemplateStatusCommand(
                CurrentCompanyContext,
                reviewStatusId,
                new UpdateOrderTemplateStatusDto
                {
                    Name = "Approved",
                    Color = OrderStatusColors.Green,
                    IsStarted = false,
                    IsFinal = true
                }));

            var statuses = await QueryAsync(new GetOrderTemplateStatusesQuery(CurrentCompanyContext, seed.TemplateId));
            Assert.Contains(statuses, x =>
                x.Id == reviewStatusId &&
                x.Name == "Approved" &&
                x.IsFinal);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                SendAsync(new UpdateOrderTemplateStatusCommand(
                    CurrentCompanyContext,
                    reviewStatusId,
                    new UpdateOrderTemplateStatusDto
                    {
                        Name = "Approved",
                        Color = OrderStatusColors.Green,
                        IsStarted = true,
                        IsFinal = false
                    })));

            Assert.Equal("Стартовый статус уже существует", ex.Message);
        }
    }

    [Fact]
    public async Task AddTransition_and_remove_transition_update_available_transitions()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var seed = await SeedTemplateAsync(companyId, membershipId);

        Guid reviewStatusId;
        await using (var scope = Fixture.CreateAsyncScope())
        {
            reviewStatusId = await ProductConfiguratorServiceTestData.AddStatusAsync(
                scope.ServiceProvider,
                seed.TemplateId,
                companyId,
                "Review");
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            await SendAsync(new AddOrderTemplateStatusTransitionCommand(
                CurrentCompanyContext,
                seed.CompletedStatusId,
                reviewStatusId));

            var transitions = await QueryAsync(new GetAvailableOrderTemplateStatusTransitionsQuery(
                CurrentCompanyContext,
                seed.CompletedStatusId));
            var transition = Assert.Single(transitions);
            Assert.Equal(reviewStatusId.ToString(), transition.Id);
            Assert.Equal("Review", transition.Name);

            await SendAsync(new RemoveOrderTemplateStatusTransitionCommand(
                CurrentCompanyContext,
                seed.CompletedStatusId,
                reviewStatusId));

            Assert.Empty(await QueryAsync(new GetAvailableOrderTemplateStatusTransitionsQuery(
                CurrentCompanyContext,
                seed.CompletedStatusId)));
        }
    }

    [Fact]
    public async Task AddTransition_rejects_self_transition_and_cross_template_transition()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var first = await SeedTemplateAsync(companyId, membershipId, "First template");
        var second = await SeedTemplateAsync(companyId, membershipId, "Second template");

        var self = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            SendAsync(new AddOrderTemplateStatusTransitionCommand(
                CurrentCompanyContext,
                first.DraftStatusId,
                first.DraftStatusId)));
        Assert.Equal("Нельзя сделать переход в самого себя", self.Message);

        var crossTemplate = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            SendAsync(new AddOrderTemplateStatusTransitionCommand(
                CurrentCompanyContext,
                first.DraftStatusId,
                second.CompletedStatusId)));
        Assert.Equal("Статусы принадлежат разным шаблонам", crossTemplate.Message);
    }

    [Fact]
    public async Task DeleteStatus_removes_custom_status_and_rejects_started_status()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);
        var seed = await SeedTemplateAsync(companyId, membershipId);

        Guid reviewStatusId;
        await using (var scope = Fixture.CreateAsyncScope())
        {
            reviewStatusId = await ProductConfiguratorServiceTestData.AddStatusAsync(
                scope.ServiceProvider,
                seed.TemplateId,
                companyId,
                "Review");
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();

            await SendAsync(new DeleteOrderTemplateStatusCommand(CurrentCompanyContext, reviewStatusId));

            Assert.False(await db.Set<OrderStatusEntity>().AnyAsync(x => x.Id == reviewStatusId));

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                SendAsync(new DeleteOrderTemplateStatusCommand(CurrentCompanyContext, seed.DraftStatusId)));

            Assert.Equal("Нельзя удалить стартовый статус", ex.Message);
        }
    }

    [Fact]
    public async Task Status_mutations_for_another_company_are_rejected()
    {
        var ownerCompanyId = Guid.NewGuid();
        var intruderCompanyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, membershipId);
        var seed = await SeedTemplateAsync(ownerCompanyId, membershipId);

        SetCurrentMember(intruderCompanyId, Guid.NewGuid());

        var addException = await Assert.ThrowsAsync<NotFoundException>(() =>
            SendAsync(new AddOrderTemplateStatusCommand(
                CurrentCompanyContext,
                seed.TemplateId,
                new CreateOrderTemplateStatusDto
                {
                    Name = "Intruder",
                    Color = OrderStatusColors.Blue
                })));

        Assert.Equal("Шаблон типа заказа не найден", addException.Message);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            SendAsync(new DeleteOrderTemplateStatusCommand(CurrentCompanyContext, seed.CompletedStatusId)));
    }

    private async Task<ProductConfiguratorServiceTestData.TemplateSeed> SeedTemplateAsync(
        Guid companyId,
        Guid membershipId,
        string templateName = "Installation order")
    {
        await using var scope = Fixture.CreateAsyncScope();

        return await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
            scope.ServiceProvider,
            companyId,
            membershipId,
            templateName);
    }
}
