using System.Text.Json;
using Core.CPQ.Framework.Bus.RabbitMq.Messages;
using Core.CPQ.Framework.Common.Time;
using Core.CPQ.WebPrices.Application.Persistence;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Outbox;

/// <summary>
/// EF Core реализация outbox writer-а WebPrices.
/// </summary>
internal sealed class EfWebPricesOutbox(
    WebPricesDbContext dbContext,
    IClock clock)
    : IWebPricesOutbox
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task AddAsync<TMessage>(
        string exchange,
        string routingKey,
        TMessage message,
        DateTime? availableAt = null,
        bool persistent = true,
        CancellationToken ct = default)
        where TMessage : RabbitMqMessage
    {
        ArgumentNullException.ThrowIfNull(message);

        var messageType = typeof(TMessage).Name;
        var clrType = typeof(TMessage).AssemblyQualifiedName ?? typeof(TMessage).FullName ?? messageType;
        var payload = JsonSerializer.Serialize(message, JsonOptions);

        var outboxMessage = WebPriceOutboxMessage.Create(
            message.MessageId,
            exchange,
            routingKey,
            messageType,
            clrType,
            payload,
            persistent,
            clock.UtcNow,
            availableAt);

        await dbContext.WebPriceOutboxMessages.AddAsync(outboxMessage, ct);
    }
}
