using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Настройки поведения компонента WebPrices.
/// </summary>
public sealed class WebPriceSearchProcessingOptions
{
    /// <summary>
    /// Режим получения поисковой выдачи для задачи.
    /// </summary>
    public WebPriceSearchMode SearchMode { get; set; } = WebPriceSearchMode.Sync;

    /// <summary>
    /// Начальная задержка перед первым опросом deferred search operation.
    /// </summary>
    public TimeSpan DeferredInitialPollDelay { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Максимальная задержка между опросами deferred search operation.
    /// </summary>
    public TimeSpan DeferredMaxPollDelay { get; set; } = TimeSpan.FromMinutes(1);

    /// <summary>
    /// Минимальный интервал между submit-вызовами deferred search provider-а.
    /// </summary>
    public TimeSpan DeferredSubmitMinInterval { get; set; } = TimeSpan.FromMilliseconds(200);

    /// <summary>
    /// Начальная задержка повторной отправки deferred search request после retryable ошибки.
    /// </summary>
    public TimeSpan DeferredSubmitRetryInitialDelay { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Максимальная задержка повторной отправки deferred search request.
    /// </summary>
    public TimeSpan DeferredSubmitRetryMaxDelay { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Максимальное число deferred search requests, опрашиваемых за один запуск scheduler-а.
    /// </summary>
    public int MaxDeferredPollsPerRun { get; set; } = 200;

    /// <summary>
    /// Интервал запуска scheduler-а deferred search polling.
    /// </summary>
    public TimeSpan SchedulerInterval { get; set; } = TimeSpan.FromSeconds(10);
}
