using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Application.Queries.OrderVariants;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Core.CPQ.ProductConfigurator.IntegrationTests.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Handlers.OrderVariants;

public sealed class OrderVariantOwnershipIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task CreateVariant_for_another_company_order_is_forbidden()
    {
        var ownerCompanyId = Guid.NewGuid();
        var ownerUserId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, ownerUserId);
        var ownerOrder = await CreateOrderAsync(ownerCompanyId, ownerUserId);

        SetCurrentMember(Guid.NewGuid(), Guid.NewGuid());

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            SendAsync(new CreateOrderVariantCommand(CurrentCompanyContext, ownerOrder.OrderId)));
    }

    [Fact]
    public async Task GetVariant_rejects_variant_from_another_order()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var firstOrder = await CreateOrderAsync(companyId, membershipId);
        var secondOrder = await CreateOrderAsync(companyId, membershipId);

        await Assert.ThrowsAsync<NotFoundException<OrderVariant>>(() =>
            QueryAsync(new GetOrderVariantQuery(
                CurrentCompanyContext,
                secondOrder.OrderId,
                firstOrder.VariantId)));
    }

    [Fact]
    public async Task Variant_mutations_reject_variant_from_another_order()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var firstOrder = await CreateOrderAsync(companyId, membershipId);
        var secondOrder = await CreateOrderAsync(companyId, membershipId);

        await Assert.ThrowsAsync<NotFoundException<OrderVariant>>(() =>
            SendAsync(new CopyOrderVariantCommand(
                CurrentRequestContext,
                secondOrder.OrderId,
                firstOrder.VariantId)));

        await Assert.ThrowsAsync<NotFoundException<OrderVariant>>(() =>
            SendAsync(new SetPriorityOrderVariantCommand(
                CurrentCompanyContext,
                secondOrder.OrderId,
                firstOrder.VariantId)));

        await Assert.ThrowsAsync<NotFoundException<OrderVariant>>(() =>
            SendAsync(new DeleteOrderVariantCommand(
                CurrentCompanyContext,
                secondOrder.OrderId,
                firstOrder.VariantId)));
    }

    private async Task<(Guid OrderId, Guid VariantId)> CreateOrderAsync(
        Guid companyId,
        Guid membershipId)
    {
        ProductConfiguratorServiceTestData.TemplateSeed seed;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            seed = await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
                scope.ServiceProvider,
                companyId,
                membershipId,
                $"Order template {Guid.NewGuid():N}");
        }

        var orderId = await SendAsync(new CreateOrderCommand(
            CurrentRequestContext,
            new CreateOrderRequest(seed.TemplateId)));

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();
            var variantId = await db.Set<OrderVariantEntity>()
                .Where(x => x.OrderId == orderId)
                .Select(x => x.Id)
                .SingleAsync();

            return (orderId, variantId);
        }
    }
}
