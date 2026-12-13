using System.Reflection;
using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Mongo.Contracts;
using Core.CPQ.Framework.Mongo.Helpers;
using MongoDB.Driver;

namespace Core.CPQ.Framework.Mongo.Repository;

public abstract class WriteDbOperations<T> : IWriteDbOperations<T> where T : MongoBase
{
    private readonly IMongoCollection<T> _collection;
    
    public UpdateDefinitionBuilder<T> U => Builders<T>.Update;

    public FilterDefinitionBuilder<T> F => Builders<T>.Filter;

    private readonly ICurrentUserAccessor _currentUserService;

    protected WriteDbOperations(IMongoDatabase database, ICurrentUserAccessor currentUserServices)
    {
        var collectionName = GetCollectionName(typeof(T));
        _collection = database.GetCollection<T>(collectionName);
        _currentUserService = currentUserServices;
    }


    private string GetCollectionName(Type type)
    {
        var collectionName = type.GetCustomAttribute<CollectionNameAttribute>()?.CollectionName ?? throw new InvalidOperationException($"Missing CollectionName attribute on {type.FullName}");
        return collectionName;
    }
    
    public virtual async Task DeleteByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        await _collection.DeleteOneAsync(F.Eq(x => x.Id, id), cancellationToken);
    }
    
    public virtual async Task<string> InsertAsync(T entity,  CancellationToken cancellationToken = default)
    {
        entity.Id ??= IdGenerator.NewId;
        entity.AuditInfo = new Audit(_currentUserService);
        await _collection.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return entity.Id;
    }

    public virtual async Task ReplaceAsync(string id, T entity, CancellationToken cancellationToken = default)
    {
        entity.AuditInfo = new Audit(_currentUserService);
        await  _collection.ReplaceOneAsync(F.Eq(x => x.Id, id), entity, cancellationToken: cancellationToken);
    }

    public virtual async Task UpdateAsync(string id, UpdateDefinition<T> update, CancellationToken cancellationToken = default)
    {
        
        var auditUpdate = U
            .Set(x => x.AuditInfo!.UpdatedId, ResolveAuditSubjectId())
            .Set(x => x.AuditInfo!.UpdatedName, _currentUserService.Fio)
            .Set(x => x.AuditInfo!.UpdatedAt, DateTime.UtcNow);
        var combineUpdate = U.Combine(update, auditUpdate);
        await _collection.UpdateOneAsync(F.Eq(x => x.Id, id), combineUpdate, cancellationToken: cancellationToken);
    }
    
    public virtual async Task UpdateManyAsync(
        UpdateDefinition<T> update,
        FilterDefinition<T>? filter,
        CancellationToken cancellationToken = default)
    {
        var auditUpdate = U
            .Set(x => x.AuditInfo!.UpdatedId, ResolveAuditSubjectId())
            .Set(x => x.AuditInfo!.UpdatedName, _currentUserService.Fio)
            .Set(x => x.AuditInfo!.UpdatedAt, DateTime.UtcNow);
    
        var combined = U.Combine(update, auditUpdate);

        await _collection.UpdateManyAsync(filter, combined, cancellationToken: cancellationToken);
    }
    
    public virtual async Task UpdateAsync(
        UpdateDefinition<T> update,
        FilterDefinition<T>? filter,
        CancellationToken cancellationToken = default)
    {
        var auditUpdate = U
            .Set(x => x.AuditInfo!.UpdatedId, ResolveAuditSubjectId())
            .Set(x => x.AuditInfo!.UpdatedName, _currentUserService.Fio)
            .Set(x => x.AuditInfo!.UpdatedAt, DateTime.UtcNow);
        var combined = U.Combine(update, auditUpdate);
        await _collection.UpdateOneAsync(filter, combined, cancellationToken: cancellationToken);
    }
    
    public async Task<UpdateResult> UpdateResultAsync(
        UpdateDefinition<T> update,
        FilterDefinition<T> filter,
        CancellationToken cancellationToken = default)
    {
        var auditUpdate = U
            .Set(x => x.AuditInfo!.UpdatedId, ResolveAuditSubjectId())
            .Set(x => x.AuditInfo!.UpdatedName, _currentUserService.Fio)
            .Set(x => x.AuditInfo!.UpdatedAt, DateTime.UtcNow);
        var combined = U.Combine(update, auditUpdate);
        return await _collection.UpdateOneAsync(filter, combined, cancellationToken: cancellationToken);
    }
    
    public virtual async Task DeleteAsync(
        FilterDefinition<T> filter,
        CancellationToken cancellationToken = default)
    {
        await _collection.DeleteOneAsync(filter, cancellationToken);
    }
    

    public virtual async Task DeleteManyAsync(FilterDefinition<T> filter, CancellationToken cancellationToken = default)
    {
         await _collection.DeleteManyAsync(filter, cancellationToken: cancellationToken);
    }

    private string? ResolveAuditSubjectId()
    {
        return (_currentUserService.MembershipId
                ?? _currentUserService.AccountId)?.ToString();
    }
}
