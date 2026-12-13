using MongoDB.Driver;

namespace Core.CPQ.Framework.Mongo.Contracts;

public interface IWriteDbOperations<T> where T : class
{
    public FilterDefinitionBuilder<T> F { get; }
    public UpdateDefinitionBuilder<T> U { get; }

    Task<string> InsertAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(string _id, UpdateDefinition<T> update, CancellationToken cancellationToken = default);

    Task UpdateManyAsync(
        UpdateDefinition<T> update,
        FilterDefinition<T>? filter,
        CancellationToken cancellationToken = default);
    
    Task UpdateAsync(UpdateDefinition<T> update,
        FilterDefinition<T> filter, CancellationToken cancellationToken = default);
    
    Task<UpdateResult> UpdateResultAsync(
        UpdateDefinition<T> update,
        FilterDefinition<T> filter,
        CancellationToken cancellationToken = default);
    
    
    Task DeleteByIdAsync(string _id, CancellationToken cancellationToken = default);

    Task DeleteAsync(
        FilterDefinition<T> filter,
        CancellationToken cancellationToken = default);
    
    Task DeleteManyAsync(
        FilterDefinition<T> filter,
        CancellationToken cancellationToken = default);
    Task ReplaceAsync(string _id, T entity, CancellationToken cancellationToken = default);
    
}
