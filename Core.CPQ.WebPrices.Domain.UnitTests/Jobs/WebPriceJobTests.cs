using Core.CPQ.Framework.Common;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.UnitTests.Jobs;

public sealed class WebPriceJobTests
{
    [Fact]
    public void Create_CreatesQueuedJobWithSourceFile()
    {
        var job = CreateJob();

        Assert.NotEqual(Guid.Empty, job.Id);
        Assert.Equal(WebPriceJobStatus.Queued, job.Status);
        Assert.Equal("products.xlsx", job.OriginalFileName);
        Assert.Equal("web-prices/source.xlsx", job.SourceObjectName);
        Assert.Equal(Guid.Parse("22222222-2222-2222-2222-222222222222"), job.AuditInfo.CreatedBy);
    }

    [Fact]
    public void Start_SwitchesToRunning()
    {
        var now = new DateTime(2026, 6, 19, 10, 0, 0, DateTimeKind.Utc);
        var job = CreateJob();

        job.Start(now);

        Assert.Equal(WebPriceJobStatus.Running, job.Status);
        Assert.Equal(now, job.StartedAt);
    }

    [Fact]
    public void Cancel_CancelsPendingAndProcessingItems()
    {
        var now = new DateTime(2026, 6, 19, 10, 0, 0, DateTimeKind.Utc);
        var job = CreateJob();
        job.AddItem(2, "A1", "lamp a1");
        job.Items.Single().StartProcessing(now);

        job.Cancel(now.AddMinutes(1));

        Assert.Equal(WebPriceJobStatus.Cancelled, job.Status);
        Assert.Equal(WebPriceItemStatus.Cancelled, job.Items.Single().Status);
    }

    [Fact]
    public void AddItem_DeduplicatesQueryResultByQueryKeyInsideJob()
    {
        var job = CreateJob();

        var first = job.AddItem(10, "A1", "  Кабель\tЁлка 10 мм ");
        var second = job.AddItem(13, "A2", "кабель е\u0308лка   10 мм");

        Assert.Equal(2, job.Items.Count);
        Assert.Single(job.QueryResults);
        Assert.Equal(first.QueryResultId, second.QueryResultId);
        Assert.Equal("кабель елка 10 мм", job.QueryResults.Single().QueryKey);
    }

    [Fact]
    public void Resume_ReturnsCancelledJobAndItemsToQueue()
    {
        var now = new DateTime(2026, 6, 19, 10, 0, 0, DateTimeKind.Utc);
        var job = CreateJob();
        job.AddItem(2, "A1", "lamp a1");
        job.Items.Single().StartProcessing(now);
        job.Cancel(now.AddMinutes(1));

        job.Resume(now.AddMinutes(2));

        Assert.Equal(WebPriceJobStatus.Queued, job.Status);
        Assert.Null(job.FinishedAt);
        Assert.Null(job.CancelledAt);
        Assert.Equal(WebPriceItemStatus.Pending, job.Items.Single().Status);
        Assert.Null(job.Items.Single().StartedAt);
    }

    [Fact]
    public void Resume_ResetsFailedQueryResultAndLinkedItems()
    {
        var now = new DateTime(2026, 6, 19, 10, 0, 0, DateTimeKind.Utc);
        var job = CreateJob();
        var item = job.AddItem(2, "A1", "lamp a1");
        var queryResult = job.QueryResults.Single();
        queryResult.StartProcessing(now);
        queryResult.MarkSearchFailed("search failed", now.AddSeconds(1));
        job.SyncItemsFromQueryResult(queryResult.Id);
        job.Fail("job failed", now.AddSeconds(2));

        job.Resume(now.AddSeconds(3));

        Assert.Equal(WebPriceJobStatus.Queued, job.Status);
        Assert.Equal(WebPriceItemStatus.Pending, queryResult.Status);
        Assert.Equal(WebPriceItemStatus.Pending, item.Status);
        Assert.Empty(queryResult.Error);
        Assert.Empty(item.Error);
        Assert.Null(queryResult.CompletedAt);
        Assert.Null(item.FinishedAt);
    }

    [Fact]
    public void Resume_PreservesFoundQueryResultAndResetsOnlyUnsuccessfulLinkedItems()
    {
        var now = new DateTime(2026, 6, 19, 10, 0, 0, DateTimeKind.Utc);
        var job = CreateJob();
        var foundItem = job.AddItem(2, "A1", "lamp a1");
        var failedItem = job.AddItem(3, "A2", "lamp a2");
        var foundQueryResult = job.QueryResults.Single(x => x.Id == foundItem.QueryResultId);
        var failedQueryResult = job.QueryResults.Single(x => x.Id == failedItem.QueryResultId);
        var candidate = CreateCandidate(foundQueryResult.Id);

        foundQueryResult.StartProcessing(now);
        foundQueryResult.MarkFound([candidate], now.AddSeconds(1));
        job.SyncItemsFromQueryResult(foundQueryResult.Id);
        failedQueryResult.StartProcessing(now);
        failedQueryResult.MarkNoPriceFound("not found", now.AddSeconds(1));
        job.SyncItemsFromQueryResult(failedQueryResult.Id);
        job.Fail("job failed", now.AddSeconds(2));

        job.Resume(now.AddSeconds(3));

        Assert.Equal(WebPriceItemStatus.Found, foundQueryResult.Status);
        Assert.Equal(WebPriceItemStatus.Found, foundItem.Status);
        Assert.Same(candidate, foundQueryResult.Candidates.Single());
        Assert.Equal(WebPriceItemStatus.Pending, failedQueryResult.Status);
        Assert.Equal(WebPriceItemStatus.Pending, failedItem.Status);
        Assert.Empty(failedQueryResult.Candidates);
    }

    [Fact]
    public void Complete_SavesResultFile()
    {
        var now = new DateTime(2026, 6, 19, 10, 0, 0, DateTimeKind.Utc);
        var job = CreateJob();
        job.Start(now);

        job.Complete("web-prices/result.xlsx", now.AddMinutes(1));

        Assert.Equal(WebPriceJobStatus.Completed, job.Status);
        Assert.Equal("web-prices/result.xlsx", job.ResultObjectName);
    }

    private static WebPriceJob CreateJob()
    {
        return WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222")),
            "products.xlsx",
            "web-prices/source.xlsx",
            10,
            "Товар");
    }

    private static WebPriceJobCandidate CreateCandidate(Guid queryResultId)
    {
        return WebPriceJobCandidate.Create(
            queryResultId,
            125m,
            "Supplier",
            "supplier.example",
            "https://supplier.example/lamp",
            "Lamp",
            "Lamp",
            PriceExtractionMethod.JsonLd);
    }
}
