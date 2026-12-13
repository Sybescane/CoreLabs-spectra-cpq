using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class OrderCommentRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<OrderCommentEntity, OrderComment>(context), IOrderCommentRepository
{
    public async Task<List<OrderComment>> GetByCursorAsync(
        Guid orderId,
        DateTime? before,
        int limit,
        CancellationToken ct = default)
    {
        limit = limit is < 1 or > 200 ? 50 : limit;

        var query = Set.Where(x => x.OrderId == orderId);

        if (before.HasValue)
            query = query.Where(x => x.CreatedAt < before.Value);

        var entities = await query
            .OrderByDescending(x => x.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    protected override OrderComment ToModel(OrderCommentEntity entity) => entity.ToModel();

    protected override OrderCommentEntity ToEntity(OrderComment model) => model.ToEntity();
}
