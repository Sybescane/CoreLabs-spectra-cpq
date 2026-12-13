using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class OrderVariantRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<OrderVariantEntity, OrderVariant>(context), IOrderVariantRepository
{
    public override Task AddAsync(OrderVariant variant, CancellationToken ct = default)
    {
        return Set.AddAsync(new OrderVariantEntity
        {
            Id = variant.Id,
            CompanyId = variant.CompanyId,
            OrderId = variant.OrderId,
            IsPriority = variant.IsPriority
        }, ct).AsTask();
    }

    public async Task<OrderVariant?> GetDomainByIdAsync(Guid variantId, CancellationToken ct = default)
    {
        var variant = await GetByIdAsync(variantId, ct);

        return variant is null
            ? null
            : OrderVariant.Restore(
                variant.Id,
                variant.CompanyId,
                variant.OrderId,
                variant.IsPriority);
    }

    public async Task<List<OrderVariant>> GetByOrderId(
        Guid orderId,
        Guid companyId,
        CancellationToken ct)
    {
        var entities = await Set
            .Where(x => x.OrderId == orderId && x.CompanyId == companyId)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    protected override OrderVariant ToModel(OrderVariantEntity entity) => entity.ToModel();

    protected override OrderVariantEntity ToEntity(OrderVariant model) => model.ToEntity();
}
