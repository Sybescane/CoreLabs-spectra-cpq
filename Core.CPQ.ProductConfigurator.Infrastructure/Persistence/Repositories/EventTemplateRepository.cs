using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class EventTemplateRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<EventTemplateEntity, EventTemplate>(context), IEventTemplateRepository
{
    public async Task<EventTemplate?> GetFull(Guid id, Guid companyId, CancellationToken ct = default)
    {
        var entity = await Set
            .AsNoTracking()
            .Include(x => x.Fields)
            .Include(x => x.Statuses)
            .ThenInclude(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        return entity is null ? null : ToModel(entity);
    }


    public async Task<List<EventTemplate>> GetByIdsAsync(Guid[] ids, CancellationToken ct = default)
    {
        var entities = await Set
            .AsNoTracking()
            .Include(x => x.Fields)
            .Include(x => x.Statuses)
            .ThenInclude(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public async Task<EventTemplate?> GetByNameAndCompanyAsync(
        string name,
        Guid companyId,
        CancellationToken ct = default)
    {
        var entity = await Set
            .AsNoTracking()
            .Include(x => x.Fields)
            .Include(x => x.Statuses)
            .ThenInclude(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.Name == name, ct);

        return entity is null ? null : ToModel(entity);
    }

    public Task<List<EventTemplateShortResponse>> GetShortListAsync(
        Guid companyId,
        CancellationToken ct = default)
    {
        return Set
            .AsNoTracking()
            .AsSplitQuery()
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.Name)
            .Select(x => new EventTemplateShortResponse(
                x.Id,
                x.Name,
                x.Description,
                x.AuditInfo.UpdatedAt,
                x.Statuses
                    .Select(status => new EventTemplateStatusShortResponse(
                        status.Id,
                        status.Name,
                        status.Color))
                    .ToList()))
            .ToListAsync(ct);
    }

    public Task UpdateInfoAsync(
        Guid id,
        Guid companyId,
        string name,
        string? description,
        DateTime updatedAt,
        Guid updatedBy,
        CancellationToken ct = default)
    {
        return Set
            .Where(x => x.Id == id && x.CompanyId == companyId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Name, name)
                .SetProperty(x => x.Description, description)
                .SetProperty(x => x.AuditInfo.UpdatedAt, updatedAt)
                .SetProperty(x => x.AuditInfo.UpdatedBy, updatedBy.ToString()), ct);
    }

    public Task AddFieldAsync(
        Guid templateId,
        FieldDefinition field,
        CancellationToken ct = default)
    {
        return Context.Set<EventTemplateFieldEntity>()
            .AddAsync(field.ToEventTemplateFieldEntity(templateId), ct)
            .AsTask();
    }

    public void UpdateField(Guid templateId, FieldDefinition field)
    {
        Context.Set<EventTemplateFieldEntity>().Update(field.ToEventTemplateFieldEntity(templateId));
    }

    public Task DeleteFieldAsync(
        Guid templateId,
        Guid fieldId,
        CancellationToken ct = default)
    {
        return Context.Set<EventTemplateFieldEntity>()
            .Where(x => x.EventTemplateId == templateId && x.Id == fieldId)
            .ExecuteDeleteAsync(ct);
    }

    public Task AddStatusAsync(
        EventStatus status,
        CancellationToken ct = default)
    {
        return Context.Set<EventStatusEntity>()
            .AddAsync(status.ToEntity(), ct)
            .AsTask();
    }

    public Task UpdateStatusAsync(
        Guid templateId,
        Guid statusId,
        string name,
        string color,
        bool isStarted,
        bool isFinal,
        CancellationToken ct = default)
    {
        return Context.Set<EventStatusEntity>()
            .Where(x => x.Id == statusId && x.EventTemplateId == templateId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.Name, name)
                .SetProperty(x => x.Color, color)
                .SetProperty(x => x.IsStarted, isStarted)
                .SetProperty(x => x.IsFinal, isFinal), ct);
    }

    public Task DeleteStatusAsync(
        Guid templateId,
        Guid statusId,
        CancellationToken ct = default)
    {
        return Context.Set<EventStatusEntity>()
            .Where(x => x.Id == statusId && x.EventTemplateId == templateId)
            .ExecuteDeleteAsync(ct);
    }

    public Task AddTransitionAsync(
        Guid fromStatusId,
        Guid targetStatusId,
        CancellationToken ct = default)
    {
        return Context.Set<EventStatusTransitionEntity>().AddAsync(new EventStatusTransitionEntity
        {
            FromStatusId = fromStatusId,
            ToStatusId = targetStatusId
        }, ct).AsTask();
    }

    public Task DeleteTransitionAsync(
        Guid fromStatusId,
        Guid targetStatusId,
        CancellationToken ct = default)
    {
        return Context.Set<EventStatusTransitionEntity>()
            .Where(x => x.FromStatusId == fromStatusId &&
                        x.ToStatusId == targetStatusId)
            .ExecuteDeleteAsync(ct);
    }

    protected override EventTemplate ToModel(EventTemplateEntity entity) => entity.ToModel();

    protected override EventTemplateEntity ToEntity(EventTemplate model) => model.ToEntity();
}
