using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Компонент публикации событий или сообщений WebPrices.
/// </summary>
public interface IWebPriceLinksReadyPublisher
{
    Task PublishAsync(
        WebPriceJob job,
        WebPriceQueryResult queryResult,
        IReadOnlyCollection<WebSearchLink> links,
        CancellationToken ct = default);
}
