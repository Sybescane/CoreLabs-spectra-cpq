using Core.CPQ.Framework.Common;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Core.CPQ.WebPrices.Infrastructure.Persistence.Repositories;
using Core.CPQ.WebPrices.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.WebPrices.IntegrationTests.Persistence;

[Collection(WebPricesIntegrationTestCollection.Name)]
public sealed class WebPriceQueryResultRepositoryIntegrationTests(
    WebPricesIntegrationTestFixture fixture)
{
    [Fact]
    public async Task ListDueQueryResultIdsAsync_ReturnsOnlyDueWaitingResultsForActiveJobs()
    {
        await fixture.ResetDatabaseAsync();

        var now = new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc);
        var activeJob = CreateJob(now);
        var dueFirst = AddWaitingItem(activeJob, 2, "P-1", "lamp due first", now, now.AddMinutes(-2));
        var dueSecond = AddWaitingItem(activeJob, 3, "P-2", "lamp due second", now, now.AddMinutes(-1));
        AddWaitingItem(activeJob, 4, "P-3", "lamp future", now, now.AddMinutes(1));
        activeJob.AddItem(5, "P-4", "lamp pending", now);

        var terminalJob = CreateJob(now);
        var terminalDue = AddWaitingItem(terminalJob, 2, "T-1", "terminal due", now, now.AddMinutes(-3));
        terminalJob.Fail("terminal", now);

        await using (var arrangeContext = fixture.CreateContext())
        {
            arrangeContext.WebPriceJobs.AddRange(activeJob, terminalJob);
            await arrangeContext.SaveChangesAsync();
        }

        await using var assertContext = fixture.CreateContext();
        var repository = new WebPriceQueryResultRepository(assertContext);

        var ids = await repository.ListDueQueryResultIdsAsync(now, take: 10);

        Assert.Equal([dueFirst.Id, dueSecond.Id], ids);
        Assert.DoesNotContain(terminalDue.Id, ids);
    }

    [Fact]
    public async Task SaveChanges_RejectsDuplicateQueryKeyInsideSameJob()
    {
        await fixture.ResetDatabaseAsync();

        var now = new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc);
        var job = CreateJob(now);

        await using var context = fixture.CreateContext();
        context.WebPriceJobs.Add(job);
        await context.SaveChangesAsync();

        context.WebPriceQueryResults.AddRange(
            WebPriceQueryResult.Create(job.Id, "Lamp", "lamp", 7, WebPriceSearchMode.Deferred, now),
            WebPriceQueryResult.Create(job.Id, " lamp ", "lamp", 7, WebPriceSearchMode.Deferred, now));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    private static WebPriceJob CreateJob(DateTime createdAt)
    {
        return WebPriceJob.Create(
            Guid.NewGuid(),
            AuditInfo.Create(Guid.NewGuid(), createdAt),
            "products.xlsx",
            "web-prices/source.xlsx",
            7,
            "Товар",
            searchMode: WebPriceSearchMode.Deferred);
    }

    private static WebPriceQueryResult AddWaitingItem(
        WebPriceJob job,
        int rowNumber,
        string productId,
        string query,
        DateTime now,
        DateTime nextPollAt)
    {
        var item = job.AddItem(rowNumber, productId, query, now);
        var queryResult = job.QueryResults.Single(x => x.Id == item.QueryResultId);
        queryResult.StartProcessing(now.AddMinutes(-5));
        queryResult.MarkSubmitted($"operation-{rowNumber}", now.AddMinutes(-4), nextPollAt);
        job.SyncItemsFromQueryResult(queryResult.Id);

        return queryResult;
    }
}
