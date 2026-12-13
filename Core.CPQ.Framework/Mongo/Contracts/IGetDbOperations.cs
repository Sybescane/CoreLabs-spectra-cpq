using System.Linq.Expressions;
using MongoDB.Driver;

namespace Core.CPQ.Framework.Mongo.Contracts;

public interface IGetDbOperations<T> where T : class
{
    public SortDefinitionBuilder<T> Sort { get; }
    public ProjectionDefinitionBuilder<T> Projection {  get; }
    public FilterDefinitionBuilder<T> Filter { get; }
    
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    public Task<T?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    public Task<List<T>> GetByIdsAsync(string[] ids);
    public Task<T?> GetAsync(FilterDefinition<T> filter, SortDefinition<T>? sorting = null,
        CancellationToken cancellationToken = default);

    public Task<List<TProjection>> GetAllAsync<TProjection>(
        FilterDefinition<T> filter,
        SortDefinition<T>? sorting = null,
        ProjectionDefinition<T, TProjection>? projection = null,
        CancellationToken cancellationToken = default);

    public Task<List<T>> GetAllAsync(
        FilterDefinition<T> filter,
        SortDefinition<T>? sorting = null,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(FilterDefinition<T>? filter = null, CancellationToken cancellationToken = default);
    
    Task<List<T>> GetByPageAsync(int numberPage = 1, int sizePage = 10, FilterDefinition<T>? filter = null, CancellationToken cancellationToken = default);

    Task<List<T>> GetByCursorAsync(FilterDefinition<T> filter,
        SortDefinition<T> sort,
        int limit,
        CancellationToken cancellationToken = default);
    
    public IAsyncEnumerable<T> GetLazyAsync(
        FilterDefinition<T> filter,
        SortDefinition<T>? sorting = null,
        CancellationToken cancellationToken = default);
}
