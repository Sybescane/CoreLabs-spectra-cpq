using System.Linq.Expressions;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IApplicationRepository<T>
    where T : class
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<T>> GetAllAsync(CancellationToken ct = default);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task AddAsync(T model, CancellationToken ct = default);
    Task AddRangeAsync(T[] models, CancellationToken ct = default);
    void Update(T model);
    void Delete(T model);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<int> DeleteManyAsync(List<Guid> ids, CancellationToken ct);
}
