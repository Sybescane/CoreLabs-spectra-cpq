using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Провайдер внешней или доменной возможности WebPrices.
/// </summary>
public interface IWebSearchProvider
{
    Task<IReadOnlyCollection<WebSearchLink>> SearchAsync(
        string query,
        int limit,
        CancellationToken ct = default);
}
