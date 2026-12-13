using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Queries.Orders;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Core.CPQ.ProductConfigurator.IntegrationTests.Services;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Handlers.Orders;

public sealed class OrderHandlerIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task CreateOrder_persists_order_with_default_status_variant_and_form_values()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        ProductConfiguratorServiceTestData.TemplateSeed seed;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            seed = await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
                scope.ServiceProvider,
                companyId,
                membershipId);
        }

        Guid orderId;

        orderId = await SendAsync(new CreateOrderCommand(
            CurrentRequestContext,
            new CreateOrderRequest(seed.TemplateId)));

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();

            var order = await QueryAsync(new GetOrderQuery(CurrentCompanyContext, orderId));

            Assert.Equal(orderId, order.Id);
            Assert.Equal(1, order.Number);
            Assert.Equal(seed.TemplateId, order.TemplateId);
            Assert.Equal("Installation order", order.TemplateName);
            Assert.Equal(seed.DraftStatusId, order.Status.Id);
            Assert.True(order.Status.IsStarted);
            Assert.False(order.Status.IsFinal);
            Assert.Contains(seed.CompletedStatusId, order.Status.Transitions);

            var form = Assert.Single(order.OrderData);
            Assert.Equal("Common fields", form.FormName);
            var field = Assert.Single(form.Fields);
            Assert.Equal(seed.TextFieldId, field.FieldId);
            Assert.Equal("Initial customer", field.Value);

            var variant = await db.Set<OrderVariantEntity>().SingleAsync(x => x.OrderId == orderId);
            Assert.True(variant.IsPriority);
        }
    }

    [Fact]
    public async Task CreateOrder_generates_sequential_numbers_per_company()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        ProductConfiguratorServiceTestData.TemplateSeed seed;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            seed = await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
                scope.ServiceProvider,
                companyId,
                membershipId);
        }

        await SendAsync(new CreateOrderCommand(CurrentRequestContext, new CreateOrderRequest(seed.TemplateId)));
        await SendAsync(new CreateOrderCommand(CurrentRequestContext, new CreateOrderRequest(seed.TemplateId)));

        var orders = await QueryAsync(new GetOrdersQuery(CurrentCompanyContext));

        Assert.Equal([1, 2], orders.Select(x => x.Number).Order().ToArray());
    }

    [Fact]
    public async Task UpdateField_validates_and_persists_order_field_value()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var (orderId, seed) = await CreateOrderAsync(companyId, membershipId);

        await SendAsync(new UpdateOrderFieldCommand(
            CurrentCompanyContext,
            orderId,
            seed.TextFieldId,
            "Updated customer"));

        var order = await QueryAsync(new GetOrderQuery(CurrentCompanyContext, orderId));
        var field = Assert.Single(Assert.Single(order.OrderData).Fields);

        Assert.Equal("Updated customer", field.Value);
    }

    [Fact]
    public async Task UpdateField_with_invalid_value_does_not_change_persisted_value()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var (orderId, seed) = await CreateOrderAsync(companyId, membershipId);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            SendAsync(new UpdateOrderFieldCommand(
                CurrentCompanyContext,
                orderId,
                seed.TextFieldId,
                "x")));

        Assert.Contains(seed.TextFieldKey, ex.Message);

        var order = await QueryAsync(new GetOrderQuery(CurrentCompanyContext, orderId));
        var field = Assert.Single(Assert.Single(order.OrderData).Fields);

        Assert.Equal("Initial customer", field.Value);
    }

    [Fact]
    public async Task UpdateOrderStatus_allows_configured_transition_and_rejects_reverse_transition()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var (orderId, seed) = await CreateOrderAsync(companyId, membershipId);

        var transitions = await QueryAsync(new GetAvailableOrderStatusTransitionsQuery(CurrentCompanyContext, orderId));
        var transition = Assert.Single(transitions);
        Assert.Equal(seed.CompletedStatusId.ToString(), transition.Id);

        await SendAsync(new UpdateOrderStatusCommand(CurrentRequestContext, orderId, seed.CompletedStatusId));

        var completedOrder = await QueryAsync(new GetOrderQuery(CurrentCompanyContext, orderId));
        Assert.Equal(seed.CompletedStatusId, completedOrder.Status.Id);
        Assert.True(completedOrder.Status.IsFinal);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            SendAsync(new UpdateOrderStatusCommand(CurrentRequestContext, orderId, seed.DraftStatusId)));

        Assert.Equal("Переход запрещён", ex.Message);
    }

    [Fact]
    public async Task DeleteOrder_removes_order_and_its_field_values()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var (orderId, _) = await CreateOrderAsync(companyId, membershipId);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();

            await SendAsync(new DeleteOrderCommand(CurrentCompanyContext, orderId));

            await Assert.ThrowsAsync<NotFoundException<Order>>(() =>
                QueryAsync(new GetOrderQuery(CurrentCompanyContext, orderId)));
            Assert.False(await db.Set<FieldValueEntity>().AnyAsync(x =>
                x.OwnerType == FieldValueOwnerType.Order &&
                x.OwnerId == orderId));
        }
    }

    [Fact]
    public async Task DeleteOrder_for_another_company_is_forbidden()
    {
        var ownerCompanyId = Guid.NewGuid();
        var intruderCompanyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, membershipId);

        var (orderId, _) = await CreateOrderAsync(ownerCompanyId, membershipId);

        SetCurrentMember(intruderCompanyId, Guid.NewGuid());

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            SendAsync(new DeleteOrderCommand(CurrentCompanyContext, orderId)));
    }

    [Fact]
    public async Task CreateOrder_for_another_company_template_is_forbidden()
    {
        var ownerCompanyId = Guid.NewGuid();
        var intruderCompanyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, membershipId);

        ProductConfiguratorServiceTestData.TemplateSeed seed;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            seed = await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
                scope.ServiceProvider,
                ownerCompanyId,
                membershipId);
        }

        SetCurrentMember(intruderCompanyId, Guid.NewGuid());

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            SendAsync(new CreateOrderCommand(
                CurrentRequestContext,
                new CreateOrderRequest(seed.TemplateId))));
    }

    private async Task<(Guid OrderId, ProductConfiguratorServiceTestData.TemplateSeed Seed)> CreateOrderAsync(
        Guid companyId,
        Guid membershipId)
    {
        ProductConfiguratorServiceTestData.TemplateSeed seed;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            seed = await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
                scope.ServiceProvider,
                companyId,
                membershipId);
        }

        var orderId = await SendAsync(new CreateOrderCommand(
            CurrentRequestContext,
            new CreateOrderRequest(seed.TemplateId)));

        return (orderId, seed);
    }
}
