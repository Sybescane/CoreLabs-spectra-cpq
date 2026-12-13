using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IOrderRepository : IApplicationRepository<Order>
{
    Task<Order?> GetWithStatus(Guid orderId, Guid companyId, CancellationToken ct = default);
    Task<List<Order>> GetAllWithStatus(Guid companyId, CancellationToken ct = default);
    Task<int?> GetMaxNumber(Guid companyId, CancellationToken ct = default);
}
