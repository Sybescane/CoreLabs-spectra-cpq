using System.Text.Json;
using Core.CPQ.Framework.Common.Time;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Contract.Messages;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Компонент публикации событий или сообщений WebPrices.
/// </summary>
internal sealed class WebPriceLinksReadyPublisher(
    IClock clock,
    IWebPricesOutbox outbox)
    : IWebPriceLinksReadyPublisher
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Сохраняет найденные ссылки и публикует событие готовности к page extraction.
    /// </summary>
    public async Task PublishAsync(
        WebPriceJob job,
        WebPriceQueryResult queryResult,
        IReadOnlyCollection<WebSearchLink> links,
        CancellationToken ct = default)
    {
        var now = clock.UtcNow;
        var linksJson = JsonSerializer.Serialize(links, JsonOptions);
        queryResult.MarkLinksReady(linksJson, now);
        job.SyncItemsFromQueryResult(queryResult.Id);

        await outbox.AddAsync(
            WebPricesRabbitMqTopology.Exchange,
            WebPricesRabbitMqTopology.QueryLinksReadyRoutingKey,
            new WebPriceQueryLinksReady(job.Id, queryResult.Id, now) { CorrelationId = job.Id },
            ct: ct);
    }
}
