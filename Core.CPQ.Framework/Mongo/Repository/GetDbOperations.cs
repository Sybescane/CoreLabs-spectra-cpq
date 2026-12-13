using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Core.CPQ.Framework.Mongo.Contracts;
using MongoDB.Driver;

namespace Core.CPQ.Framework.Mongo.Repository;
public abstract class GetDbOperations<T> : IGetDbOperations<T> where T : MongoBase
{
    private readonly IMongoCollection<T> _collection;
    public SortDefinitionBuilder<T> Sort => Builders<T>.Sort;
    public ProjectionDefinitionBuilder<T> Projection => Builders<T>.Projection;
    public FilterDefinitionBuilder<T> Filter => Builders<T>.Filter;

    public IndexKeysDefinitionBuilder<T> I => Builders<T>.IndexKeys;

    public GetDbOperations(IMongoDatabase database)
    {
        var collectionName = GetCollectionName(typeof(T));
        _collection = database.GetCollection<T>(collectionName);
    }
    
    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
    {
        return await _collection.Find(predicate).Limit(1).AnyAsync();
    }


    private string GetCollectionName(Type type)
    {
        var collectionName = type.GetCustomAttribute<CollectionNameAttribute>()?.CollectionName ?? throw new InvalidOperationException($"Missing CollectionName attribute on {type.FullName}");
        return collectionName;
    }

    public virtual async Task<T?> GetByIdAsync(string _id, CancellationToken cancellationToken = default)
    {
        return await _collection.Find(x => x.Id == _id).FirstOrDefaultAsync(cancellationToken: cancellationToken);
    }
    
    public virtual async Task<List<T>> GetByIdsAsync(string[] ids)
    {
        if (ids == null || !ids.Any())
        {
            return new List<T>();
        }

        var filter = Filter.In(x => x.Id, ids);
        return await _collection.Find(filter).ToListAsync();
    }

    public virtual async Task<T?> GetAsync(FilterDefinition<T> filter, SortDefinition<T>? sorting = null,
        CancellationToken cancellationToken = default)
    {
        var find =  _collection.Find(filter);
        if (sorting is not null)
            find.Sort(sorting);
        return await find.FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<List<TProjection>> GetAllAsync<TProjection>(
        FilterDefinition<T> filter,
        SortDefinition<T>? sorting = null,
        ProjectionDefinition<T, TProjection>? projection = null,
        CancellationToken cancellationToken = default)
    {
        var find = _collection.Find(filter);

        if (sorting is not null)
            find = find.Sort(sorting);

        if (projection is not null)
            return await find.Project(projection).ToListAsync(cancellationToken);

        return (List<TProjection>)(object)await find.ToListAsync(cancellationToken);
    }

    public virtual async Task<List<T>> GetAllAsync(
        FilterDefinition<T> filter,
        SortDefinition<T>? sorting = null,
        CancellationToken cancellationToken = default)
    {
        var find = _collection.Find(filter);

        if (sorting is not null)
            find = find.Sort(sorting);

        return await find.ToListAsync(cancellationToken);
    }



    public virtual async Task<List<T>> GetByPageAsync(int numberPage = 1, int sizePage = 10, FilterDefinition<T>? filter = null, CancellationToken cancellationToken = default)
    {
        filter ??= FilterDefinition<T>.Empty;
        return await _collection.Find(filter)
            .Skip((numberPage - 1) * sizePage)
            .Limit(sizePage)
            .ToListAsync(cancellationToken);
    }
    
    public virtual async Task<List<T>> GetByCursorAsync(
        FilterDefinition<T> filter,
        SortDefinition<T> sort,
        int limit,
        CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(filter)
            .Sort(sort)
            .Limit(limit)
            .ToListAsync(cancellationToken);
    }
    
    public virtual async Task<int> CountAsync(FilterDefinition<T>? filter = null, CancellationToken cancellationToken = default)
    {
        var count = await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        return int.Parse(count.ToString());
    }

    public virtual async IAsyncEnumerable<T> GetLazyAsync(
        FilterDefinition<T> filter,
        SortDefinition<T>? sorting = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var find = _collection.Find(filter);
        if (sorting != null)
            find = find.Sort(sorting);

        using var cursor = await find.ToCursorAsync(cancellationToken);

        while (await cursor.MoveNextAsync(cancellationToken))
        {
            foreach (var doc in cursor.Current)
                yield return doc;
        }
    }

    public async Task CreateManyIndexesAsync(params CreateIndexModel<T>[] models)
    {
        await _collection.Indexes.CreateManyAsync(models);
    }
}
