using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IOrderVariantRepository : IApplicationRepository<OrderVariant>
{
    Task<OrderVariant?> GetDomainByIdAsync(Guid variantId, CancellationToken ct = default);

    Task<List<OrderVariant>> GetByOrderId(Guid orderId, Guid companyId, CancellationToken ct);
}
