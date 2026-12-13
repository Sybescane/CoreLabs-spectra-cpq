using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Компонент выбора правила или стратегии WebPrices.
/// </summary>
internal sealed class DefaultWebPriceTargetUnitResolver : IWebPriceTargetUnitResolver
{
    /// <summary>
    /// Определяет target unit.
    /// </summary>
    public string? ResolveTargetUnit(WebPriceQueryResult queryResult, PriceMeasurement source)
    {
        return source.Unit is "м" or "км"
            ? "м"
            : source.Unit;
    }
}
