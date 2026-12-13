using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IEventStatusRepository : IApplicationRepository<EventStatus>
{
    Task UpdateAsync(EventStatus status, CancellationToken ct = default);
    Task<EventStatus?> GetDefaultStatusAsync(Guid templateId, CancellationToken ct = default);
    Task<EventStatus?> GetWithTransitionsAsync(Guid id, CancellationToken ct = default);
    Task<List<EventStatus>> GetByTemplateIdAsync(Guid templateId, CancellationToken ct = default);
    Task<List<AvailableEventStatusTransitionResponse>> GetAvailableTransitionsAsync(
        Guid statusId,
        CancellationToken ct = default);
    Task DeleteByTemplateAsync(Guid templateId, Guid companyId, CancellationToken ct = default);
    Task AddTransitionAsync(Guid fromId, Guid toId, CancellationToken ct = default);
    Task RemoveTransitionAsync(Guid fromId, Guid toId, CancellationToken ct = default);
}
