using Core.CPQ.Framework.Common.Time;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Ограничивает частоту submit-вызовов deferred search provider-а.
/// </summary>
internal sealed class DeferredWebSearchSubmitThrottle(
    IClock clock,
    IOptions<WebPriceSearchProcessingOptions> options)
    : IDeferredWebSearchSubmitThrottle
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private DateTime _nextSubmitAt = DateTime.MinValue;

    /// <summary>
    /// Ограничивает частоту отправки deferred search requests внешнему провайдеру.
    /// </summary>
    public async Task WaitAsync(CancellationToken ct = default)
    {
        var interval = options.Value.DeferredSubmitMinInterval;
        if (interval <= TimeSpan.Zero)
            return;

        await _semaphore.WaitAsync(ct);
        try
        {
            var now = clock.UtcNow;
            if (_nextSubmitAt > now)
                await Task.Delay(_nextSubmitAt - now, ct);

            _nextSubmitAt = clock.UtcNow.Add(interval);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
