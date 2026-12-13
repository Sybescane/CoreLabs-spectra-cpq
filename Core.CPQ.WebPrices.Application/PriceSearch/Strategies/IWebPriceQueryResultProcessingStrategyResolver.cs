using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch.Strategies;

/// <summary>
/// Компонент выбора стратегии обработки результата уникального запроса WebPrices.
/// </summary>
public interface IWebPriceQueryResultProcessingStrategyResolver
{
    IWebPriceQueryResultProcessingStrategy Resolve(WebPriceSearchMode mode);
}
