using Core.CPQ.Framework.Bus.RabbitMq.Consumers;
using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Contract.Messages;

namespace Core.CPQ.WebPrices.Worker.Consumers;

/// <summary>
/// RabbitMQ consumer, который преобразует входящее сообщение WebPrices в CQRS-команду.
/// </summary>
internal sealed class WebPriceQueryResultProcessingRequestedConsumer(IDispatcher dispatcher)
    : IRabbitMessageConsumer<WebPriceQueryResultProcessingRequested>
{
    /// <summary>
    /// Обрабатывает входящее RabbitMQ-сообщение WebPrices.
    /// </summary>
    public async Task Consume(
        WebPriceQueryResultProcessingRequested message,
        RabbitConsumeContext context,
        CancellationToken ct = default)
    {
        await dispatcher.Send(
            new ProcessWebPriceQueryResultCommand(message.JobId, message.QueryResultId),
            ct);
    }
}
