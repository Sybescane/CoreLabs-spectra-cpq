using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch.Strategies;

/// <summary>
/// Стратегия обработки уникального результата запроса WebPrices-задачи.
/// </summary>
public interface IWebPriceQueryResultProcessingStrategy
{
    WebPriceSearchMode Mode { get; }

    Task ProcessAsync(
        WebPriceJob job,
        WebPriceQueryResult queryResult,
        CancellationToken ct = default);
}
