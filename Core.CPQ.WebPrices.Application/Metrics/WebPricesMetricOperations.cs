namespace Core.CPQ.WebPrices.Application.Metrics;

/// <summary>
/// Имена операций, используемые в метриках стоимости и внешних вызовов WebPrices.
/// </summary>
public static class WebPricesMetricOperations
{
    /// <summary>
    /// Имя операции синхронного поиска для метрик.
    /// </summary>
    public const string SyncSearch = "sync_search";

    /// <summary>
    /// Имя операции отправки deferred search для метрик.
    /// </summary>
    public const string DeferredSubmit = "deferred_submit";

    /// <summary>
    /// Имя операции опроса deferred search для метрик.
    /// </summary>
    public const string DeferredPoll = "deferred_poll";
}
