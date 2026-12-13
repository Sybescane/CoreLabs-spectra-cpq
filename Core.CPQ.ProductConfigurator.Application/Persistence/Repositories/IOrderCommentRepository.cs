using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IOrderCommentRepository : IApplicationRepository<OrderComment>
{
    Task<List<OrderComment>> GetByCursorAsync(
        Guid orderId,
        DateTime? before,
        int limit,
        CancellationToken ct = default);
}
