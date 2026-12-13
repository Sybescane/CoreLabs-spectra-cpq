using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IProductPriceSnapshotRepository : IApplicationRepository<ProductPriceSnapshot>
{
    Task<ProductPriceSnapshot?> GetActiveByProductIdAsync(
        Guid productId,
        CancellationToken ct = default);

    Task<Dictionary<Guid, ProductPriceSnapshot>> GetActiveByProductIdsAsync(
        IReadOnlyCollection<Guid> productIds,
        CancellationToken ct = default);

    Task<List<ProductPriceSnapshot>> GetHistoryByProductIdAsync(
        Guid productId,
        CancellationToken ct = default);

    Task<List<ProductPriceSnapshot>> GetByVariantIdAsync(
        Guid variantId,
        CancellationToken ct = default);
}
