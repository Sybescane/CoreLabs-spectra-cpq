using System.Linq.Expressions;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal abstract class ApplicationRepository<TEntity, TModel>(ProductConfiguratorDbContext context)
    : IApplicationRepository<TModel>
    where TEntity : Entity
    where TModel : class
{
    protected readonly ProductConfiguratorDbContext Context = context;
    protected readonly DbSet<TEntity> Set = context.Set<TEntity>();

    public virtual async Task<TModel?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await Set
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return entity is null ? null : ToModel(entity);
    }

    public virtual async Task<List<TModel>> GetAllAsync(CancellationToken ct = default)
    {
        var entities = await Set.ToListAsync(ct);
        return entities.Select(ToModel).ToList();
    }

    public virtual async Task<List<TModel>> FindAsync(
        Expression<Func<TModel, bool>> predicate,
        CancellationToken ct = default)
    {
        var compiled = predicate.Compile();
        var models = await GetAllAsync(ct);
        return models.Where(compiled).ToList();
    }

    public virtual async Task AddAsync(TModel model, CancellationToken ct = default)
    {
        await Set.AddAsync(ToEntity(model), ct);
    }

    public virtual async Task AddRangeAsync(TModel[] models, CancellationToken ct = default)
    {
        await Set.AddRangeAsync(models.Select(ToEntity), ct);
    }

    public virtual void Update(TModel model)
    {
        Set.Update(ToEntity(model));
    }

    public virtual void Delete(TModel model)
    {
        Set.Remove(ToEntity(model));
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync(ct);
    }

    public Task<int> DeleteManyAsync(List<Guid> ids, CancellationToken ct)
    {
        if (ids.Count == 0)
            return Task.FromResult(0);

        return Set
            .Where(x => ids.Contains(x.Id))
            .ExecuteDeleteAsync(ct);
    }

    protected abstract TModel ToModel(TEntity entity);

    protected abstract TEntity ToEntity(TModel model);
}
