using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Domain.Fields;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IEventTemplateRepository : IApplicationRepository<EventTemplate>
{
    Task<EventTemplate?> GetFull(Guid id, Guid companyId, CancellationToken ct = default);
    Task<List<EventTemplate>> GetByIdsAsync(Guid[] ids, CancellationToken ct = default);
    Task<EventTemplate?> GetByNameAndCompanyAsync(
        string name,
        Guid companyId,
        CancellationToken ct = default);
    Task<List<EventTemplateShortResponse>> GetShortListAsync(
        Guid companyId,
        CancellationToken ct = default);

    Task UpdateInfoAsync(
        Guid id,
        Guid companyId,
        string name,
        string? description,
        DateTime updatedAt,
        Guid updatedBy,
        CancellationToken ct = default);

    Task AddFieldAsync(
        Guid templateId,
        FieldDefinition field,
        CancellationToken ct = default);

    void UpdateField(Guid templateId, FieldDefinition field);

    Task DeleteFieldAsync(
        Guid templateId,
        Guid fieldId,
        CancellationToken ct = default);

    Task AddStatusAsync(
        EventStatus status,
        CancellationToken ct = default);

    Task UpdateStatusAsync(
        Guid templateId,
        Guid statusId,
        string name,
        string color,
        bool isStarted,
        bool isFinal,
        CancellationToken ct = default);

    Task DeleteStatusAsync(
        Guid templateId,
        Guid statusId,
        CancellationToken ct = default);

    Task AddTransitionAsync(
        Guid fromStatusId,
        Guid targetStatusId,
        CancellationToken ct = default);

    Task DeleteTransitionAsync(
        Guid fromStatusId,
        Guid targetStatusId,
        CancellationToken ct = default);
}
