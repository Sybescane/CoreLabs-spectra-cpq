namespace Core.CPQ.WebPrices.Application.Metrics;

/// <summary>
/// Настройки поведения компонента WebPrices.
/// </summary>
public sealed class WebPricesMetricsOptions
{
    /// <summary>
    /// Стоимость одного синхронного search request в рублях для метрик.
    /// </summary>
    public decimal SyncSearchCostRub { get; set; } = 0.488m;

    /// <summary>
    /// Стоимость submit-вызова deferred search в рублях для метрик.
    /// </summary>
    public decimal DeferredSubmitCostRub { get; set; } = 0.0305m;

    /// <summary>
    /// Стоимость poll-вызова deferred search в рублях для метрик.
    /// </summary>
    public decimal DeferredPollCostRub { get; set; }
}
