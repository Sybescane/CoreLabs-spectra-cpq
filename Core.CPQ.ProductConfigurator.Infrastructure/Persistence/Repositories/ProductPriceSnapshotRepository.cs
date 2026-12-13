using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal sealed class ProductPriceSnapshotRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<ProductPriceSnapshotEntity, ProductPriceSnapshot>(context),
        IProductPriceSnapshotRepository
{
    public async Task<ProductPriceSnapshot?> GetActiveByProductIdAsync(
        Guid productId,
        CancellationToken ct = default)
    {
        var entity = await Set
            .AsNoTracking()
            .Where(x =>
                x.ProductId == productId &&
                x.Status != ProductPriceSnapshotStatus.Superseded)
            .OrderByDescending(x => x.PricedAt)
            .FirstOrDefaultAsync(ct);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<Dictionary<Guid, ProductPriceSnapshot>> GetActiveByProductIdsAsync(
        IReadOnlyCollection<Guid> productIds,
        CancellationToken ct = default)
    {
        if (productIds.Count == 0)
            return [];

        var ids = productIds.ToArray();

        var entities = await Set
            .AsNoTracking()
            .Where(x =>
                ids.Contains(x.ProductId) &&
                x.Status != ProductPriceSnapshotStatus.Superseded)
            .OrderByDescending(x => x.PricedAt)
            .ToListAsync(ct);

        return entities
            .GroupBy(x => x.ProductId)
            .ToDictionary(
                x => x.Key,
                x => ToModel(x.First()));
    }

    public async Task<List<ProductPriceSnapshot>> GetHistoryByProductIdAsync(
        Guid productId,
        CancellationToken ct = default)
    {
        var entities = await Set
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.PricedAt)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public async Task<List<ProductPriceSnapshot>> GetByVariantIdAsync(
        Guid variantId,
        CancellationToken ct = default)
    {
        var entities = await Set
            .AsNoTracking()
            .Where(x => x.VariantId == variantId)
            .OrderByDescending(x => x.PricedAt)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    protected override ProductPriceSnapshot ToModel(ProductPriceSnapshotEntity entity)
    {
        return entity.ToModel();
    }

    protected override ProductPriceSnapshotEntity ToEntity(ProductPriceSnapshot model)
    {
        return model.ToEntity();
    }
}
