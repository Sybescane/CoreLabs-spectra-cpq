using System.Diagnostics;
using Core.CPQ.Framework.Common.Time;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Contract.Messages;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.PriceSearch.Strategies;

/// <summary>
/// Стратегия обработки результата уникального запроса WebPrices-задачи через deferred search API.
/// </summary>
internal sealed class DeferredWebPriceJobProcessingStrategy(
    IClock clock,
    IWebPriceJobRepository jobRepository,
    IWebPricesUnitOfWork unitOfWork,
    IWebPricesOutbox outbox,
    IDeferredWebSearchProvider searchProvider,
    IDeferredWebSearchSubmitThrottle submitThrottle,
    IOptions<WebPriceSearchProcessingOptions> options,
    ILogger<DeferredWebPriceJobProcessingStrategy> logger,
    IWebPricesMetrics? metrics = null)
    : IWebPriceQueryResultProcessingStrategy
{
    /// <summary>
    /// Режим поиска, реализуемый данной стратегией.
    /// </summary>
    public WebPriceSearchMode Mode => WebPriceSearchMode.Deferred;

    /// <summary>
    /// Обрабатывает результат уникального запроса WebPrices-задачи выбранной стратегией.
    /// </summary>
    public async Task ProcessAsync(
        WebPriceJob job,
        WebPriceQueryResult queryResult,
        CancellationToken ct = default)
    {
        if (await ShouldStopProcessingAsync(job, ct))
            return;

        if (!queryResult.CanSubmitOrContinueDeferredSearch())
            return;

        if (queryResult.NextPollAt is { } nextAttemptAt && nextAttemptAt > clock.UtcNow)
            return;

        await SubmitAsync(job, queryResult, ct);
    }

    private async Task SubmitAsync(
        WebPriceJob job,
        WebPriceQueryResult queryResult,
        CancellationToken ct)
    {
        var startedAt = clock.UtcNow;
        queryResult.StartProcessing(startedAt);
        job.SyncItemsFromQueryResult(queryResult.Id);
        await unitOfWork.SaveChangesAsync(ct);

        try
        {
            var throttleStopwatch = Stopwatch.StartNew();
            await submitThrottle.WaitAsync(ct);
            metrics?.RecordDeferredSubmitThrottleWait(throttleStopwatch.Elapsed);

            var submission = await searchProvider.SubmitDeferredAsync(
                queryResult.Query,
                queryResult.MaxLinks,
                ct);
            metrics?.RecordExternalSearch(
                WebPriceSearchMode.Deferred,
                WebPricesMetricOperations.DeferredSubmit,
                succeeded: true);
            metrics?.RecordDeferredSubmission(succeeded: true, retryable: false);

            var submittedAt = clock.UtcNow;
            queryResult.MarkSubmitted(
                submission.OperationId,
                submittedAt,
                submittedAt.Add(GetInitialPollDelay()));
            job.SyncItemsFromQueryResult(queryResult.Id);
        }
        catch (Exception ex)
        {
            var retryable = IsRetryableSubmitException(ex);
            metrics?.RecordExternalSearch(
                WebPriceSearchMode.Deferred,
                WebPricesMetricOperations.DeferredSubmit,
                succeeded: false,
                ex);
            metrics?.RecordDeferredSubmission(succeeded: false, retryable, ex);
            logger.LogWarning(
                ex,
                "Deferred web price search submit failed for job {JobId}, query result {QueryResultId}",
                job.Id,
                queryResult.Id);

            var failedAt = clock.UtcNow;
            if (retryable)
                await ScheduleSubmitRetryAsync(job, queryResult, failedAt, ex.Message, ct);
            else
            {
                queryResult.MarkSearchFailed(ex.Message, failedAt);
                job.SyncItemsFromQueryResult(queryResult.Id);
                RecordCompletedItems(job, queryResult.Id);
            }
        }

        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task ScheduleSubmitRetryAsync(
        WebPriceJob job,
        WebPriceQueryResult queryResult,
        DateTime failedAt,
        string error,
        CancellationToken ct)
    {
        var retryAt = failedAt.Add(GetSubmitRetryDelay(queryResult));
        queryResult.ScheduleSubmissionRetry(error, failedAt, retryAt);
        job.SyncItemsFromQueryResult(queryResult.Id);

        await outbox.AddAsync(
            WebPricesRabbitMqTopology.Exchange,
            WebPricesRabbitMqTopology.QueryResultProcessingRequestedRoutingKey,
            new WebPriceQueryResultProcessingRequested(job.Id, queryResult.Id, failedAt) { CorrelationId = job.Id },
            availableAt: retryAt,
            ct: ct);
        metrics?.RecordDeferredSubmitRetryScheduled();
    }

    private async Task<bool> ShouldStopProcessingAsync(WebPriceJob job, CancellationToken ct)
    {
        var actualStatus = await jobRepository.GetStatusAsync(job.Id, ct)
                           ?? throw new InvalidOperationException("Web price job not found.");

        if (!WebPriceJob.IsTerminalStatus(actualStatus))
            return false;

        logger.LogInformation(
            "Web price job {JobId} processing stopped because actual status is {Status}",
            job.Id,
            actualStatus);

        return true;
    }

    private void RecordCompletedItems(WebPriceJob job, Guid queryResultId)
    {
        foreach (var item in job.Items.Where(x => x.QueryResultId == queryResultId && x.IsProcessed))
            metrics?.RecordItemCompleted(job.SearchMode, item);
    }

    private TimeSpan GetInitialPollDelay()
    {
        return options.Value.DeferredInitialPollDelay > TimeSpan.Zero
            ? options.Value.DeferredInitialPollDelay
            : TimeSpan.FromSeconds(5);
    }

    private TimeSpan GetSubmitRetryDelay(WebPriceQueryResult queryResult)
    {
        var initialDelay = options.Value.DeferredSubmitRetryInitialDelay > TimeSpan.Zero
            ? options.Value.DeferredSubmitRetryInitialDelay
            : TimeSpan.FromSeconds(30);
        var maxDelay = options.Value.DeferredSubmitRetryMaxDelay > TimeSpan.Zero
            ? options.Value.DeferredSubmitRetryMaxDelay
            : TimeSpan.FromMinutes(5);
        var multiplier = 1 << Math.Min(queryResult.PollAttempts, 6);
        var ticks = initialDelay.Ticks * multiplier;

        return TimeSpan.FromTicks(Math.Min(ticks, maxDelay.Ticks));
    }

    private static bool IsRetryableSubmitException(Exception ex)
    {
        return ex is HttpRequestException { StatusCode: System.Net.HttpStatusCode.TooManyRequests }
            || ex.Message.Contains("429", StringComparison.OrdinalIgnoreCase)
            || ex.Message.Contains("Too Many Requests", StringComparison.OrdinalIgnoreCase);
    }
}
