using Core.CPQ.Framework.Auth.Abstractions;
using MongoDB.Driver;

namespace Core.CPQ.Framework.Mongo.Repository;

public class GetWithCompanyDbOperations<T>(ICurrentUserAccessor currentUserService, IMongoDatabase database)
    : GetDbOperations<T>(database)
    where T : MongoBaseWithCompanyId
{
    private FilterDefinition<T> CompanyFilter => Filter.Eq(x => x.CompanyId, currentUserService.CompanyId.ToString());

    public override async Task<T?> GetByIdAsync(string _id, CancellationToken cancellationToken = default)
    {
        var filter = Filter.And(
            Filter.Eq(x => x.Id, _id),
            CompanyFilter);
        
        return await base.GetAsync(filter, cancellationToken:cancellationToken);
    }

    public override async Task<List<T>> GetByIdsAsync(string[] ids)
    {
        if (ids == null || !ids.Any())
        {
            return new List<T>();
        } 
        
        var filter = Filter.And(
            Filter.In(x => x.Id, ids),
            CompanyFilter);
        return await base.GetAllAsync(filter);
    }

    public override async Task<List<T>> GetByPageAsync(int numberPage = 1, int sizePage = 10, FilterDefinition<T>? filter = null,
        CancellationToken cancellationToken = default)
    {
        var combinedFilter = Filter.And(filter ?? Filter.Empty, CompanyFilter);
        return await base.GetByPageAsync(numberPage, sizePage, combinedFilter, cancellationToken);
    }
    
    public override async Task<List<T>> GetByCursorAsync(
        FilterDefinition<T> filter,
        SortDefinition<T> sort,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var combinedFilter = Filter.And(filter, CompanyFilter);

        return await base.GetByCursorAsync(
            combinedFilter,
            sort,
            limit,
            cancellationToken);
    }

    public override async Task<int> CountAsync(FilterDefinition<T>? filter = null,
        CancellationToken cancellationToken = default)
    {
        var combinedFilter = Filter.And(
            filter,
            CompanyFilter);
        return await base.CountAsync(combinedFilter, cancellationToken);
    }

    public override IAsyncEnumerable<T> GetLazyAsync(FilterDefinition<T> filter,
        SortDefinition<T>? sorting = null,
        CancellationToken cancellationToken = default)
    {
        var combinedFilter = Filter.And(
            filter,
            CompanyFilter);

        return base.GetLazyAsync(combinedFilter, sorting, cancellationToken);
    }
}