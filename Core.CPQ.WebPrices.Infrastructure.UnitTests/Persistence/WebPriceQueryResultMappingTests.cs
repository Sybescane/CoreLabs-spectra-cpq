using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Core.CPQ.WebPrices.Infrastructure.UnitTests.Persistence;

public sealed class WebPriceQueryResultMappingTests
{
    [Fact]
    public void Model_MapsQueryResultsToDedicatedTableWithUniqueJobQueryKey()
    {
        using var context = CreateContext();

        var entity = GetEntityType<WebPriceQueryResult>(context);

        Assert.Equal("web_price_query_results", entity.GetTableName());
        Assert.Contains(entity.GetIndexes(), index =>
            index.IsUnique && HasProperties(index, nameof(WebPriceQueryResult.JobId), nameof(WebPriceQueryResult.QueryKey)));
        Assert.Contains(entity.GetIndexes(), index =>
            HasProperties(index, nameof(WebPriceQueryResult.Status), nameof(WebPriceQueryResult.NextPollAt)));
    }

    [Fact]
    public void Model_MapsItemsToQueryResultIdentity()
    {
        using var context = CreateContext();

        var entity = GetEntityType<WebPriceJobItem>(context);

        Assert.NotNull(entity.FindProperty(nameof(WebPriceJobItem.QueryResultId)));
        Assert.Null(entity.FindProperty("Query"));
        Assert.Null(entity.FindProperty("QueryKey"));
        Assert.Contains(entity.GetIndexes(), index =>
            HasProperties(index, nameof(WebPriceJobItem.JobId), nameof(WebPriceJobItem.QueryResultId)));
    }

    [Fact]
    public void Model_MapsCandidatesToQueryResult()
    {
        using var context = CreateContext();

        var entity = GetEntityType<WebPriceJobCandidate>(context);

        Assert.NotNull(entity.FindProperty(nameof(WebPriceJobCandidate.QueryResultId)));
        Assert.Null(entity.FindProperty("JobItemId"));
        Assert.Contains(entity.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(WebPriceQueryResult)
            && HasProperties(foreignKey, nameof(WebPriceJobCandidate.QueryResultId)));
    }

    private static WebPricesDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<WebPricesDbContext>()
            .UseNpgsql("Host=localhost;Database=corecpq_web_prices_mapping_tests")
            .Options;

        return new WebPricesDbContext(options);
    }

    private static IEntityType GetEntityType<TEntity>(WebPricesDbContext context)
    {
        return context.Model.FindEntityType(typeof(TEntity))
               ?? throw new InvalidOperationException($"Entity {typeof(TEntity).Name} is not mapped.");
    }

    private static bool HasProperties(IReadOnlyList<IPropertyBase> properties, params string[] names)
    {
        return properties.Select(x => x.Name).SequenceEqual(names);
    }

    private static bool HasProperties(IIndex index, params string[] names)
    {
        return HasProperties(index.Properties, names);
    }

    private static bool HasProperties(IForeignKey foreignKey, params string[] names)
    {
        return HasProperties(foreignKey.Properties, names);
    }
}
