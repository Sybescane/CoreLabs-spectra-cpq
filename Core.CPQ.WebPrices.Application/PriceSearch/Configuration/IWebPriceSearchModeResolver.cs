using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Компонент выбора правила или стратегии WebPrices.
/// </summary>
public interface IWebPriceSearchModeResolver
{
    WebPriceSearchMode Resolve();
}
