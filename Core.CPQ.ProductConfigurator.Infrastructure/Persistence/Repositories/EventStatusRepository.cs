using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class EventStatusRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<EventStatusEntity, EventStatus>(context), IEventStatusRepository
{
    public override Task AddAsync(EventStatus status, CancellationToken ct = default)
    {
        return Set.AddAsync(new EventStatusEntity
        {
            Id = status.Id,
            EventTemplateId = status.EventTemplateId,
            CompanyId = status.CompanyId,
            Name = status.Name,
            Color = status.Color,
            IsStarted = status.IsStarted,
            IsFinal = status.IsFinal
        }, ct).AsTask();
    }

    public async Task UpdateAsync(EventStatus status, CancellationToken ct = default)
    {
        var entity = await Set.FirstOrDefaultAsync(x => x.Id == status.Id, ct)
                     ?? throw new InvalidOperationException("Status not found");

        entity.Name = status.Name;
        entity.Color = status.Color;
        entity.IsStarted = status.IsStarted;
        entity.IsFinal = status.IsFinal;
    }

    public async Task<EventStatus?> GetDefaultStatusAsync(Guid templateId, CancellationToken ct = default)
    {
        var entity = await Set
            .Include(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .FirstOrDefaultAsync(x => x.EventTemplateId == templateId && x.IsStarted, ct);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<EventStatus?> GetWithTransitionsAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await Set
            .Include(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<List<EventStatus>> GetByTemplateIdAsync(Guid templateId, CancellationToken ct = default)
    {
        var entities = await Set
            .Include(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .Where(x => x.EventTemplateId == templateId)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public Task<List<AvailableEventStatusTransitionResponse>> GetAvailableTransitionsAsync(
        Guid statusId,
        CancellationToken ct = default)
    {
        return Context.Set<EventStatusTransitionEntity>()
            .AsNoTracking()
            .Where(t => t.FromStatusId == statusId)
            .Select(t => new AvailableEventStatusTransitionResponse
            {
                Id = t.ToStatus.Id,
                Name = t.ToStatus.Name,
                Color = t.ToStatus.Color,
                IsFinal = t.ToStatus.IsFinal
            })
            .ToListAsync(ct);
    }

    public async Task DeleteByTemplateAsync(Guid templateId, Guid companyId, CancellationToken ct = default)
    {
        var statuses = await Set
            .Where(s => s.EventTemplateId == templateId && s.CompanyId == companyId)
            .ToListAsync(ct);

        Set.RemoveRange(statuses);
    }

    public async Task AddTransitionAsync(Guid fromId, Guid toId, CancellationToken ct = default)
    {
        var exists = await Context.Set<EventStatusTransitionEntity>()
            .AnyAsync(t => t.FromStatusId == fromId && t.ToStatusId == toId, ct);

        if (!exists)
        {
            Context.Set<EventStatusTransitionEntity>().Add(new EventStatusTransitionEntity
            {
                FromStatusId = fromId,
                ToStatusId = toId
            });
        }
    }

    public async Task RemoveTransitionAsync(Guid fromId, Guid toId, CancellationToken ct = default)
    {
        var transition = await Context.Set<EventStatusTransitionEntity>()
            .FirstOrDefaultAsync(t => t.FromStatusId == fromId && t.ToStatusId == toId, ct);

        if (transition is not null)
            Context.Set<EventStatusTransitionEntity>().Remove(transition);
    }

    protected override EventStatus ToModel(EventStatusEntity entity) => entity.ToModel();

    protected override EventStatusEntity ToEntity(EventStatus model) => model.ToEntity();
}
