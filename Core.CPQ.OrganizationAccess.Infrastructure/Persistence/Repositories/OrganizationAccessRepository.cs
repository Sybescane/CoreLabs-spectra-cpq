using System.Linq.Expressions;
using Core.CPQ.Framework.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Repositories;

internal abstract class OrganizationAccessRepository<TEntity>(OrganizationAccessDbContext context) : IRepository<TEntity>
    where TEntity : Entity
{
    protected readonly OrganizationAccessDbContext Context = context;
    protected readonly DbSet<TEntity> Set = context.Set<TEntity>();

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await Set.FindAsync([id], ct);
    }

    public virtual async Task<List<TEntity>> GetAllAsync(CancellationToken ct = default)
    {
        return await Set.ToListAsync(ct);
    }

    public virtual async Task<List<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default)
    {
        return await Set.Where(predicate).ToListAsync(ct);
    }

    public virtual async Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default)
    {
        return await Set.AnyAsync(predicate, ct);
    }

    public Task<int> CountAsync(CancellationToken ct = default)
        => Set.CountAsync(ct);

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default)
        => Set.CountAsync(predicate, ct);

    public Task<List<TEntity>> GetByPageAsync(
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        return Set
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
    }

    public virtual async Task AddAsync(TEntity entity, CancellationToken ct = default)
    {
        await Set.AddAsync(entity, ct);
    }

    public virtual async Task AddRangeAsync(TEntity[] entity, CancellationToken ct = default)
    {
        await Set.AddRangeAsync(entity, ct);
    }

    public virtual void Update(TEntity entity)
    {
        Set.Update(entity);
    }

    public virtual void Delete(TEntity entity)
    {
        Set.Remove(entity);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(ct);
    }

    public Task<int> DeleteManyAsync(List<Guid>? ids, CancellationToken ct)
    {
        if (ids == null || ids.Count == 0)
            return Task.FromResult(0);

        return Set
            .Where(x => ids.Contains(x.Id))
            .ExecuteDeleteAsync(ct);
    }
}
