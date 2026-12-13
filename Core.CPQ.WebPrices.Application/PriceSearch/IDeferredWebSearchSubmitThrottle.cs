namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Контракт компонента WebPrices.
/// </summary>
public interface IDeferredWebSearchSubmitThrottle
{
    Task WaitAsync(CancellationToken ct = default);
}
