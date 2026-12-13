using Core.CPQ.Framework.Bus.RabbitMq.Consumers;
using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Contract.Messages;

namespace Core.CPQ.WebPrices.Worker.Consumers;

/// <summary>
/// RabbitMQ consumer, который преобразует входящее сообщение WebPrices в CQRS-команду.
/// </summary>
internal sealed class WebPriceQueryLinksReadyConsumer(IDispatcher dispatcher)
    : IRabbitMessageConsumer<WebPriceQueryLinksReady>
{
    /// <summary>
    /// Обрабатывает входящее RabbitMQ-сообщение WebPrices.
    /// </summary>
    public async Task Consume(
        WebPriceQueryLinksReady message,
        RabbitConsumeContext context,
        CancellationToken ct = default)
    {
        await dispatcher.Send(
            new ExtractWebPriceQueryLinksCommand(message.JobId, message.QueryResultId),
            ct);
    }
}
