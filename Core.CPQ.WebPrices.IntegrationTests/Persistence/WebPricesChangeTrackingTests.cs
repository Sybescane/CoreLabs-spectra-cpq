using Core.CPQ.Framework.Common;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Core.CPQ.WebPrices.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.WebPrices.IntegrationTests.Persistence;

public sealed class WebPricesChangeTrackingTests
{
    [Fact]
    public void MarkFound_TracksNewCandidatesAsAdded()
    {
        var options = new DbContextOptionsBuilder<WebPricesDbContext>()
            .UseNpgsql("Host=localhost;Database=unused")
            .Options;

        using var context = new WebPricesDbContext(options);
        var now = DateTime.UtcNow;
        var job = WebPriceJob.Create(
            Guid.NewGuid(),
            AuditInfo.Create(Guid.NewGuid(), now),
            "prices.xlsx",
            "source/prices.xlsx",
            maxLinks: 3,
            productColumn: null);

        job.AddItem(rowNumber: 2, productId: "p-1", query: "query");
        context.Attach(job);

        var item = job.Items.Single();
        var queryResult = job.QueryResults.Single(x => x.Id == item.QueryResultId);
        var candidate = WebPriceJobCandidate.Create(
            queryResult.Id,
            unitPrice: 100m,
            sourceName: "Source",
            sourceDomain: "example.com",
            sourceUrl: "https://example.com/product",
            searchTitle: "Product",
            extractedProductName: "Product",
            PriceExtractionMethod.JsonLd);

        queryResult.MarkFound([candidate], now);
        job.SyncItemsFromQueryResult(queryResult.Id);
        context.ChangeTracker.DetectChanges();

        Assert.Equal(EntityState.Added, context.Entry(candidate).State);
        Assert.Equal(EntityState.Modified, context.Entry(queryResult).State);
        Assert.Equal(EntityState.Modified, context.Entry(item).State);
    }
}
