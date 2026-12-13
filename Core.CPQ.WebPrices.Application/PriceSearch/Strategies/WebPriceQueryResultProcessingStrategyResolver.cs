using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch.Strategies;

/// <summary>
/// Компонент выбора стратегии обработки результата уникального запроса WebPrices.
/// </summary>
internal sealed class WebPriceQueryResultProcessingStrategyResolver(
    IEnumerable<IWebPriceQueryResultProcessingStrategy> strategies)
    : IWebPriceQueryResultProcessingStrategyResolver
{
    /// <summary>
    /// Определяет подходящее правило, режим или стратегию WebPrices.
    /// </summary>
    public IWebPriceQueryResultProcessingStrategy Resolve(WebPriceSearchMode mode)
    {
        return strategies.FirstOrDefault(x => x.Mode == mode)
               ?? throw new InvalidOperationException($"Web price query result processing strategy for mode {mode} is not registered.");
    }
}
