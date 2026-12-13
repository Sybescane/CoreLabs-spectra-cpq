using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class OrderRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<OrderEntity, Order>(context), IOrderRepository
{
    public async Task<Order?> GetWithStatus(Guid orderId, Guid companyId, CancellationToken ct = default)
    {
        var entity = await Set
            .AsNoTracking()
            .Include(x => x.CurrentStatus)
            .ThenInclude(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .FirstOrDefaultAsync(x => x.Id == orderId && x.CompanyId == companyId, ct);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<List<Order>> GetAllWithStatus(Guid companyId, CancellationToken ct = default)
    {
        var entities = await Set
            .AsNoTracking()
            .Include(x => x.CurrentStatus)
            .ThenInclude(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }
    
    public async Task<int?> GetMaxNumber(Guid companyId, CancellationToken ct = default)
    {
        return await Set
            .Where(x => x.CompanyId == companyId)
            .MaxAsync(x => (int?)x.Number, ct);
    }

    protected override Order ToModel(OrderEntity entity) => entity.ToModel();

    protected override OrderEntity ToEntity(Order model) => model.ToEntity();
}
