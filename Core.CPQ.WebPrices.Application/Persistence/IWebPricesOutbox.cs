using Core.CPQ.Framework.Bus.RabbitMq.Messages;

namespace Core.CPQ.WebPrices.Application.Persistence;

/// <summary>
/// Контракт компонента WebPrices.
/// </summary>
public interface IWebPricesOutbox
{
    Task AddAsync<TMessage>(
        string exchange,
        string routingKey,
        TMessage message,
        DateTime? availableAt = null,
        bool persistent = true,
        CancellationToken ct = default)
        where TMessage : RabbitMqMessage;
}
