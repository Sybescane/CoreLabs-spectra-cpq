using Core.CPQ.Framework.Common;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Core.CPQ.WebPrices.Infrastructure.Persistence.Repositories;
using Core.CPQ.WebPrices.IntegrationTests.Infrastructure;

namespace Core.CPQ.WebPrices.IntegrationTests.Persistence;

[Collection(WebPricesIntegrationTestCollection.Name)]
public sealed class WebPriceJobRepositoryIntegrationTests(
    WebPricesIntegrationTestFixture fixture)
{
    [Fact]
    public async Task ListItemResultsAsync_ProjectsDuplicateItemsThroughSharedQueryResultCandidates()
    {
        await fixture.ResetDatabaseAsync();

        var now = new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc);
        var job = WebPriceJob.Create(
            Guid.NewGuid(),
            AuditInfo.Create(Guid.NewGuid(), now),
            "products.xlsx",
            "web-prices/source.xlsx",
            7,
            "Товар",
            searchMode: WebPriceSearchMode.Deferred);
        var firstItem = job.AddItem(10, "A1", "  Кабель\tЁлка 10 мм ", now);
        var secondItem = job.AddItem(13, "A2", "кабель е\u0308лка   10 мм", now);
        var queryResult = Assert.Single(job.QueryResults);
        Assert.Equal(queryResult.Id, firstItem.QueryResultId);
        Assert.Equal(queryResult.Id, secondItem.QueryResultId);

        queryResult.StartProcessing(now);
        queryResult.MarkFound(
            [
                WebPriceJobCandidate.Create(
                    queryResult.Id,
                    100m,
                    "Supplier",
                    "supplier.example",
                    "https://supplier.example/a",
                    "Supplier A",
                    "Lamp A",
                    PriceExtractionMethod.JsonLd,
                    sourcePriority: 10)
            ],
            now.AddSeconds(1));
        job.SyncItemsFromQueryResult(queryResult.Id);

        await using (var arrangeContext = fixture.CreateContext())
        {
            arrangeContext.WebPriceJobs.Add(job);
            await arrangeContext.SaveChangesAsync();
        }

        await using var assertContext = fixture.CreateContext();
        var repository = new WebPriceJobRepository(assertContext);

        var results = (await repository.ListItemResultsAsync(job.Id))
            .OrderBy(x => x.RowNumber)
            .ToArray();

        Assert.Equal([10, 13], results.Select(x => x.RowNumber).ToArray());
        Assert.All(results, result =>
        {
            Assert.Equal("Кабель\tЁлка 10 мм", result.Query.Trim());
            Assert.Equal(WebPriceItemStatus.Found, result.Status);
            var candidate = Assert.Single(result.Candidates);
            Assert.Equal(100m, candidate.UnitPrice);
            Assert.Equal("https://supplier.example/a", candidate.SourceUrl);
            Assert.Equal(10, candidate.SourcePriority);
        });
    }
}
