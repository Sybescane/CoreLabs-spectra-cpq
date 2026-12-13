using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IOrderStatusRepository : IApplicationRepository<OrderStatus>
{
    Task UpdateAsync(OrderStatus status, CancellationToken ct = default);

    Task<OrderStatus?> GetDefaultStatusAsync(Guid templateId, CancellationToken ct = default);
    Task<List<OrderStatus>> GetByTemplateIdAsync(Guid templateId, CancellationToken ct = default);
    Task<List<OrderStatus>> GetByTemplateIdsAsync(Guid[] templateIds, CancellationToken ct = default);
    Task<OrderStatus?> GetWithTransitionsAsync(Guid id, CancellationToken ct = default);
    Task<List<AvailableStatusTransitionsResponse>> GetAvailableTransitionsAsync(Guid statusId, CancellationToken ct = default);
    Task DeleteByTemplateAsync(Guid templateId, Guid companyId, CancellationToken ct = default);
    Task AddTransitionAsync(Guid fromId, Guid toId, CancellationToken ct = default);
    Task RemoveTransitionAsync(Guid fromId, Guid toId, CancellationToken ct = default);
}
