using System.Diagnostics.Metrics;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.Metrics;

/// <summary>
/// Реализация метрик WebPrices для jobs, items, внешнего поиска и extraction pipeline.
/// </summary>
public sealed class WebPricesMetrics(IOptions<WebPricesMetricsOptions> options) : IWebPricesMetrics
{
    /// <summary>
    /// Имя meter-а System.Diagnostics.Metrics для WebPrices.
    /// </summary>
    public const string MeterName = "Core.CPQ.WebPrices";

    private const string Provider = "yandex";
    private const string Succeeded = "succeeded";
    private const string Failed = "failed";

    private static readonly Meter Meter = new(MeterName);

    private static readonly Counter<long> Jobs = Meter.CreateCounter<long>("webprices_jobs_total");

    private static readonly Histogram<double> JobDuration =
        Meter.CreateHistogram<double>("webprices_job_duration_ms");

    private static readonly Histogram<long> JobItemsPerJob =
        Meter.CreateHistogram<long>("webprices_job_items_per_job");

    private static readonly Counter<long> JobItems = Meter.CreateCounter<long>("webprices_job_items_total");

    private static readonly Histogram<double> JobItemDuration =
        Meter.CreateHistogram<double>("webprices_job_item_duration_ms");

    private static readonly Counter<long> ExternalSearchRequests =
        Meter.CreateCounter<long>("webprices_external_search_requests_total");

    private static readonly Counter<double> ExternalSearchCost =
        Meter.CreateCounter<double>("webprices_external_search_cost_rub");

    private static readonly Counter<long> DeferredSubmissions =
        Meter.CreateCounter<long>("webprices_deferred_submissions_total");

    private static readonly Counter<long> DeferredPolls =
        Meter.CreateCounter<long>("webprices_deferred_polls_total");

    private static readonly Counter<long> DeferredSubmitRetries =
        Meter.CreateCounter<long>("webprices_deferred_submit_retries_total");

    private static readonly Histogram<double> DeferredWaitDuration =
        Meter.CreateHistogram<double>("webprices_deferred_wait_duration_ms");

    private static readonly Histogram<double> DeferredSubmitThrottleWait =
        Meter.CreateHistogram<double>("webprices_deferred_submit_throttle_wait_ms");

    private static readonly Counter<long> PageExtractions =
        Meter.CreateCounter<long>("webprices_page_extractions_total");

    private static readonly Histogram<long> PageExtractionLinks =
        Meter.CreateHistogram<long>("webprices_page_extraction_links");

    private static readonly Histogram<long> PageExtractionCandidates =
        Meter.CreateHistogram<long>("webprices_page_extraction_candidates");

    /// <summary>
    /// Записывает метрику Job Submitted.
    /// </summary>
    public void RecordJobSubmitted(WebPriceSearchMode mode)
    {
        Jobs.Add(1, Tags(("mode", Mode(mode)), ("status", "submitted")));
    }

    /// <summary>
    /// Записывает метрику Job Items Extracted.
    /// </summary>
    public void RecordJobItemsExtracted(WebPriceSearchMode mode, int itemsCount)
    {
        JobItemsPerJob.Record(itemsCount, Tags(("mode", Mode(mode))));
    }

    /// <summary>
    /// Записывает метрику Job Completed.
    /// </summary>
    public void RecordJobCompleted(WebPriceJob job)
    {
        var tags = Tags(("mode", Mode(job.SearchMode)), ("status", JobStatus(job.Status)));
        Jobs.Add(1, tags);

        if (job.StartedAt is not null && job.FinishedAt is not null)
            JobDuration.Record((job.FinishedAt.Value - job.StartedAt.Value).TotalMilliseconds, tags);
    }

    /// <summary>
    /// Записывает метрику Item Completed.
    /// </summary>
    public void RecordItemCompleted(WebPriceSearchMode mode, WebPriceJobItem item)
    {
        var tags = Tags(("mode", Mode(mode)), ("status", ItemStatus(item.Status)));
        JobItems.Add(1, tags);

        if (item.StartedAt is not null && item.FinishedAt is not null)
            JobItemDuration.Record((item.FinishedAt.Value - item.StartedAt.Value).TotalMilliseconds, tags);
    }

    /// <summary>
    /// Записывает метрику External Search.
    /// </summary>
    public void RecordExternalSearch(
        WebPriceSearchMode mode,
        string operation,
        bool succeeded,
        Exception? exception = null)
    {
        var status = succeeded ? Succeeded : Failed;
        var tags = Tags(
            ("provider", Provider),
            ("mode", Mode(mode)),
            ("operation", operation),
            ("status", status),
            ("exception", ExceptionName(exception)));

        ExternalSearchRequests.Add(1, tags);

        if (!succeeded)
            return;

        var cost = GetCost(mode, operation);
        if (cost > 0)
            ExternalSearchCost.Add((double)cost, tags);
    }

    /// <summary>
    /// Записывает метрику Deferred Submission.
    /// </summary>
    public void RecordDeferredSubmission(bool succeeded, bool retryable, Exception? exception = null)
    {
        DeferredSubmissions.Add(
            1,
            Tags(
                ("status", succeeded ? Succeeded : Failed),
                ("retryable", retryable ? "true" : "false"),
                ("exception", ExceptionName(exception))));
    }

    /// <summary>
    /// Записывает метрику Deferred Poll.
    /// </summary>
    public void RecordDeferredPoll(DeferredSearchResultStatus status)
    {
        DeferredPolls.Add(1, Tags(("result", status.ToString().ToLowerInvariant())));
    }

    /// <summary>
    /// Записывает метрику Deferred Submit Retry Scheduled.
    /// </summary>
    public void RecordDeferredSubmitRetryScheduled()
    {
        DeferredSubmitRetries.Add(1);
    }

    /// <summary>
    /// Записывает метрику Deferred Wait.
    /// </summary>
    public void RecordDeferredWait(WebPriceQueryResult queryResult, DateTime completedAt)
    {
        if (queryResult.SubmittedAt is null)
            return;

        DeferredWaitDuration.Record(
            (completedAt - queryResult.SubmittedAt.Value).TotalMilliseconds,
            Tags(("status", ItemStatus(queryResult.Status))));
    }

    /// <summary>
    /// Записывает метрику Deferred Submit Throttle Wait.
    /// </summary>
    public void RecordDeferredSubmitThrottleWait(TimeSpan elapsed)
    {
        DeferredSubmitThrottleWait.Record(elapsed.TotalMilliseconds);
    }

    /// <summary>
    /// Записывает метрику Page Extraction.
    /// </summary>
    public void RecordPageExtraction(
        WebPriceSearchMode mode,
        int linksCount,
        int candidatesCount,
        WebPriceItemStatus status)
    {
        var tags = Tags(("mode", Mode(mode)), ("status", ItemStatus(status)));
        PageExtractions.Add(1, tags);
        PageExtractionLinks.Record(linksCount, tags);
        PageExtractionCandidates.Record(candidatesCount, tags);
    }

    private decimal GetCost(WebPriceSearchMode mode, string operation)
    {
        return mode switch
        {
            WebPriceSearchMode.Sync when operation == WebPricesMetricOperations.SyncSearch =>
                options.Value.SyncSearchCostRub,
            WebPriceSearchMode.Deferred when operation == WebPricesMetricOperations.DeferredSubmit =>
                options.Value.DeferredSubmitCostRub,
            WebPriceSearchMode.Deferred when operation == WebPricesMetricOperations.DeferredPoll =>
                options.Value.DeferredPollCostRub,
            _ => 0
        };
    }

    private static string Mode(WebPriceSearchMode mode) => mode.ToString().ToLowerInvariant();

    private static string JobStatus(WebPriceJobStatus status) => status.ToString().ToLowerInvariant();

    private static string ItemStatus(WebPriceItemStatus status) => status.ToString().ToLowerInvariant();

    private static string ExceptionName(Exception? exception) => exception?.GetType().Name ?? "none";

    private static KeyValuePair<string, object?>[] Tags(params (string Key, object? Value)[] tags)
    {
        return tags
            .Select(tag => new KeyValuePair<string, object?>(tag.Key, tag.Value))
            .ToArray();
    }
}
