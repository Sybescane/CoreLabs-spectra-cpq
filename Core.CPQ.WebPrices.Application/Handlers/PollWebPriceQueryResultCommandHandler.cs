using Core.CPQ.Framework.Common.Time;
using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает команду PollWebPriceQueryResult в пайплайне WebPrices.
/// </summary>
internal sealed class PollWebPriceQueryResultCommandHandler(
    IClock clock,
    IWebPriceJobRepository jobRepository,
    IWebPricesUnitOfWork unitOfWork,
    IDeferredWebSearchProvider searchProvider,
    IWebPriceLinksReadyPublisher linksReadyPublisher,
    IOptions<WebPriceSearchProcessingOptions> options,
    ILogger<PollWebPriceQueryResultCommandHandler> logger,
    IWebPricesMetrics? metrics = null)
    : ICommandHandler<PollWebPriceQueryResultCommand>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task Handle(PollWebPriceQueryResultCommand command, CancellationToken ct = default)
    {
        var job = await jobRepository.GetByQueryResultIdWithItemsAsync(command.QueryResultId, ct);
        if (job is null || job.IsTerminal)
            return;

        var queryResult = job.QueryResults.FirstOrDefault(x => x.Id == command.QueryResultId);
        if (queryResult is null || !queryResult.CanBePolled(clock.UtcNow))
            return;

        DeferredSearchResult result;
        try
        {
            result = await searchProvider.GetDeferredResultAsync(
                queryResult.OperationId,
                queryResult.MaxLinks,
                ct);
            metrics?.RecordExternalSearch(
                WebPriceSearchMode.Deferred,
                WebPricesMetricOperations.DeferredPoll,
                succeeded: true);
            metrics?.RecordDeferredPoll(result.Status);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            metrics?.RecordExternalSearch(
                WebPriceSearchMode.Deferred,
                WebPricesMetricOperations.DeferredPoll,
                succeeded: false,
                ex);
            logger.LogWarning(
                ex,
                "Deferred web price search poll failed for operation {OperationId}",
                queryResult.OperationId);

            var failedAt = clock.UtcNow;
            queryResult.MarkSearchFailed(ex.Message, failedAt);
            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
            metrics?.RecordDeferredWait(queryResult, failedAt);
            RecordCompletedItems(job, queryResult.Id);
            return;
        }

        var now = clock.UtcNow;
        switch (result.Status)
        {
            case DeferredSearchResultStatus.Running:
                queryResult.MarkStillRunning(now, now.Add(GetNextPollDelay(queryResult)));
                job.SyncItemsFromQueryResult(queryResult.Id);
                break;

            case DeferredSearchResultStatus.Completed:
                metrics?.RecordDeferredWait(queryResult, now);
                await linksReadyPublisher.PublishAsync(job, queryResult, result.Links, ct);
                break;

            case DeferredSearchResultStatus.Failed:
                queryResult.MarkSearchFailed(result.Error, now);
                job.SyncItemsFromQueryResult(queryResult.Id);
                metrics?.RecordDeferredWait(queryResult, now);
                RecordCompletedItems(job, queryResult.Id);
                break;

            default:
                throw new InvalidOperationException($"Unknown deferred search result status {result.Status}.");
        }

        await unitOfWork.SaveChangesAsync(ct);
    }

    private TimeSpan GetNextPollDelay(WebPriceQueryResult queryResult)
    {
        var initialDelay = options.Value.DeferredInitialPollDelay > TimeSpan.Zero
            ? options.Value.DeferredInitialPollDelay
            : TimeSpan.FromSeconds(5);
        var maxDelay = options.Value.DeferredMaxPollDelay > TimeSpan.Zero
            ? options.Value.DeferredMaxPollDelay
            : TimeSpan.FromMinutes(1);
        var multiplier = 1 << Math.Min(queryResult.PollAttempts, 6);
        var ticks = initialDelay.Ticks * multiplier;

        return TimeSpan.FromTicks(Math.Min(ticks, maxDelay.Ticks));
    }

    private void RecordCompletedItems(WebPriceJob job, Guid queryResultId)
    {
        foreach (var item in job.Items.Where(x => x.QueryResultId == queryResultId && x.IsProcessed))
            metrics?.RecordItemCompleted(job.SearchMode, item);
    }
}
