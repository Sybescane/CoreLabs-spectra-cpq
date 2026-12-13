using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class OrderStatusRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<OrderStatusEntity, OrderStatus>(context), IOrderStatusRepository
{
    public override Task AddAsync(OrderStatus status, CancellationToken ct = default)
    {
        return Set.AddAsync(status.ToEntityWithoutTransitions(), ct).AsTask();
    }

    public Task UpdateAsync(OrderStatus status, CancellationToken ct = default)
    {
        Context.Set<OrderStatusEntity>().Update(status.ToEntityWithoutTransitions());

        return Task.CompletedTask;
    }

    public async Task<OrderStatus?> GetDefaultStatusAsync(Guid templateId, CancellationToken ct = default)
    {
        var entity = await Set
            .Include(s => s.TransitionsFrom)
            .FirstOrDefaultAsync(s => s.OrderTemplateId == templateId && s.IsStarted, ct);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<List<OrderStatus>> GetByTemplateIdAsync(Guid templateId, CancellationToken ct = default)
    {
        var entities = await Set
            .Include(s => s.TransitionsFrom)
            .Where(s => s.OrderTemplateId == templateId)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public async Task<List<OrderStatus>> GetByTemplateIdsAsync(Guid[] templateIds, CancellationToken ct = default)
    {
        var entities = await Set
            .Include(s => s.TransitionsFrom)
            .Where(s => templateIds.Contains(s.OrderTemplateId))
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public async Task<OrderStatus?> GetWithTransitionsAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await Set
            .Include(s => s.TransitionsFrom)
            .ThenInclude(t => t.ToStatus)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        return entity is null ? null : ToModel(entity);
    }

    public Task<List<AvailableStatusTransitionsResponse>> GetAvailableTransitionsAsync(
        Guid statusId,
        CancellationToken ct = default)
    {
        return Context.Set<OrderStatusTransitionEntity>()
            .AsNoTracking()
            .Where(t => t.FromStatusId == statusId)
            .Select(t => new AvailableStatusTransitionsResponse
            {
                Id = t.ToStatus.Id.ToString(),
                Name = t.ToStatus.Name,
                Color = t.ToStatus.Color,
                IsFinal = t.ToStatus.IsFinal
            })
            .ToListAsync(ct);
    }

    public async Task DeleteByTemplateAsync(Guid templateId, Guid companyId, CancellationToken ct = default)
    {
        var statuses = await Set
            .Where(s => s.OrderTemplateId == templateId && s.CompanyId == companyId)
            .ToListAsync(ct);

        // Transitions удалятся каскадно
        Set.RemoveRange(statuses);
    }

    public async Task AddTransitionAsync(Guid fromId, Guid toId, CancellationToken ct = default)
    {
        var exists = await Context.Set<OrderStatusTransitionEntity>()
            .AnyAsync(t => t.FromStatusId == fromId && t.ToStatusId == toId, ct);

        if (!exists)
        {
            Context.Set<OrderStatusTransitionEntity>().Add(new OrderStatusTransitionEntity
            {
                FromStatusId = fromId,
                ToStatusId = toId
            });
        }
    }

    public async Task RemoveTransitionAsync(Guid fromId, Guid toId, CancellationToken ct = default)
    {
        var transition = await Context.Set<OrderStatusTransitionEntity>()
            .FirstOrDefaultAsync(t => t.FromStatusId == fromId && t.ToStatusId == toId, ct);

        if (transition is not null)
            Context.Set<OrderStatusTransitionEntity>().Remove(transition);
    }

    protected override OrderStatus ToModel(OrderStatusEntity entity) => entity.ToModel();

    protected override OrderStatusEntity ToEntity(OrderStatus model) => model.ToEntity();
}
