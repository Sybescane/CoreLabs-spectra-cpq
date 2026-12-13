using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IProductRepository : IApplicationRepository<Product>
{
    Task<Product?> GetDomainByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Product>> GetDomainByVariantIdAsync(Guid variantId, CancellationToken ct = default);

    Task UpdateAsync(Product product, CancellationToken ct = default);
    Task<List<Product>> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task<List<Product>> GetByVariantIdAsync(Guid variantId, CancellationToken ct = default);
    Task<List<Product>> GetByOrderAndVariantAsync(Guid orderId, Guid variantId, CancellationToken ct = default);
    Task DeleteByVariantAsync(Guid variantId, CancellationToken ct = default);
}
