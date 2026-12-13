using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class EventRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<EventEntity, DomainEvent>(context), IEventRepository
{
    public async Task<DomainEvent?> GetByIdAsync(Guid id, Guid companyId, CancellationToken ct = default)
    {
        var entity = await Set
            .AsNoTracking()
            .Include(x => x.CurrentStatus)
            .ThenInclude(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<List<DomainEvent>> GetByPeriodAsync(
        Guid companyId,
        DateTime from,
        DateTime to,
        CancellationToken ct = default)
    {
        var entities = await Set
            .AsNoTracking()
            .Include(x => x.CurrentStatus)
            .Where(x =>
                x.CompanyId == companyId &&
                x.StartedAt < to &&
                x.EndsAt > from)
            .OrderBy(x => x.StartedAt)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public Task<bool> HasExecutorOverlapAsync(
        Guid companyId,
        Guid executorId,
        DateTime startedAt,
        DateTime endsAt,
        Guid excludedEventId,
        CancellationToken ct = default)
    {
        return Set.AnyAsync(
            x => x.CompanyId == companyId &&
                 x.ExecutorId == executorId &&
                 x.Id != excludedEventId &&
                 x.StartedAt < endsAt &&
                 startedAt < x.EndsAt,
            ct);
    }

    protected override DomainEvent ToModel(EventEntity entity) => entity.ToModel();

    protected override EventEntity ToEntity(DomainEvent model) => model.ToEntity();
}
