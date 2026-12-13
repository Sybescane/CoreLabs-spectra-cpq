using Core.CPQ.Framework.Common.Time;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.WebPrices.Application.PriceSearch.Strategies;

/// <summary>
/// Стратегия обработки результата уникального запроса WebPrices-задачи.
/// </summary>
internal sealed class SyncWebPriceJobProcessingStrategy(
    IClock clock,
    IWebPriceJobRepository repository,
    IWebPricesUnitOfWork unitOfWork,
    IWebSearchProvider searchProvider,
    IWebPriceLinksReadyPublisher linksReadyPublisher,
    ILogger<SyncWebPriceJobProcessingStrategy> logger,
    IWebPricesMetrics? metrics = null)
    : IWebPriceQueryResultProcessingStrategy
{
    /// <summary>
    /// Режим поиска, реализуемый данной стратегией.
    /// </summary>
    public WebPriceSearchMode Mode => WebPriceSearchMode.Sync;

    /// <summary>
    /// Обрабатывает результат уникального запроса WebPrices-задачи выбранной стратегией.
    /// </summary>
    public async Task ProcessAsync(
        WebPriceJob job,
        WebPriceQueryResult queryResult,
        CancellationToken ct = default)
    {
        if (!queryResult.CanBeProcessed())
            return;

        var now = clock.UtcNow;
        queryResult.StartProcessing(now);
        job.SyncItemsFromQueryResult(queryResult.Id);
        await unitOfWork.SaveChangesAsync(ct);

        if (await ShouldStopProcessingAsync(job, ct))
            return;

        IReadOnlyCollection<WebSearchLink> links;
        try
        {
            links = await searchProvider.SearchAsync(queryResult.Query, queryResult.MaxLinks, ct);
            metrics?.RecordExternalSearch(
                WebPriceSearchMode.Sync,
                WebPricesMetricOperations.SyncSearch,
                succeeded: true);
        }
        catch (Exception ex)
        {
            metrics?.RecordExternalSearch(
                WebPriceSearchMode.Sync,
                WebPricesMetricOperations.SyncSearch,
                succeeded: false,
                ex);
            logger.LogWarning(
                ex,
                "Web price search failed for job {JobId}, query result {QueryResultId}",
                job.Id,
                queryResult.Id);

            queryResult.MarkSearchFailed(ex.Message, clock.UtcNow);
            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(ct);
            RecordCompletedItems(job, queryResult.Id);
            return;
        }

        if (await ShouldStopProcessingAsync(job, ct))
            return;

        await linksReadyPublisher.PublishAsync(job, queryResult, links, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private void RecordCompletedItems(WebPriceJob job, Guid queryResultId)
    {
        foreach (var item in job.Items.Where(x => x.QueryResultId == queryResultId && x.IsProcessed))
            metrics?.RecordItemCompleted(job.SearchMode, item);
    }

    private async Task<bool> ShouldStopProcessingAsync(WebPriceJob job, CancellationToken ct)
    {
        var actualStatus = await repository.GetStatusAsync(job.Id, ct)
                           ?? throw new InvalidOperationException("Web price job not found.");

        if (!WebPriceJob.IsTerminalStatus(actualStatus))
            return false;

        logger.LogInformation(
            "Web price job {JobId} processing stopped because actual status is {Status}",
            job.Id,
            actualStatus);

        return true;
    }

}
