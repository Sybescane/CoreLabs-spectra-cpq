using System.Linq.Expressions;

namespace Core.CPQ.Framework.Persistence;

public interface IRepository<TEntity>
    where TEntity : class
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<List<TEntity>> GetAllAsync(CancellationToken ct = default);

    Task<List<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default);

    Task<bool> ExistsAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default);
    
    Task<int> CountAsync(CancellationToken ct = default);

    Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken ct = default);
    
    Task<List<TEntity>> GetByPageAsync(
        int page,
        int pageSize,
        CancellationToken ct = default);

    Task AddAsync(TEntity entity, CancellationToken ct = default);
    Task AddRangeAsync(TEntity[] entity, CancellationToken ct = default);

    void Update(TEntity entity);

    void Delete(TEntity entity);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<int> DeleteManyAsync(List<Guid> ids, CancellationToken ct);
}