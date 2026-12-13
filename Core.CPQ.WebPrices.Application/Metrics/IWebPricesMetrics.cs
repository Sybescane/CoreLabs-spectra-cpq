using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;

namespace Core.CPQ.WebPrices.Application.Metrics;

/// <summary>
/// Контракт компонента WebPrices.
/// </summary>
public interface IWebPricesMetrics
{
    void RecordJobSubmitted(WebPriceSearchMode mode);

    void RecordJobItemsExtracted(WebPriceSearchMode mode, int itemsCount);

    void RecordJobCompleted(WebPriceJob job);

    void RecordItemCompleted(WebPriceSearchMode mode, WebPriceJobItem item);

    void RecordExternalSearch(
        WebPriceSearchMode mode,
        string operation,
        bool succeeded,
        Exception? exception = null);

    void RecordDeferredSubmission(bool succeeded, bool retryable, Exception? exception = null);

    void RecordDeferredPoll(DeferredSearchResultStatus status);

    void RecordDeferredSubmitRetryScheduled();

    void RecordDeferredWait(WebPriceQueryResult queryResult, DateTime completedAt);

    void RecordDeferredSubmitThrottleWait(TimeSpan elapsed);

    void RecordPageExtraction(WebPriceSearchMode mode, int linksCount, int candidatesCount, WebPriceItemStatus status);
}
