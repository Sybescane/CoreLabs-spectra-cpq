namespace Core.CPQ.Framework.Bus.RabbitMq.Services;

public interface IRabbitMQService
{
    Task PublishAsync<T>(string exchange, string routingKey, T message, bool persistent = true);
    Task PublishAsync<T>(
        string exchange,
        string routingKey,
        T message,
        string? messageId = null,
        string? correlationId = null,
        IReadOnlyDictionary<string, object?>? headers = null,
        bool persistent = true,
        CancellationToken cancellationToken = default);

    Task PublishJsonAsync(
        string exchange,
        string routingKey,
        string json,
        string? messageId = null,
        string? correlationId = null,
        IReadOnlyDictionary<string, object?>? headers = null,
        bool persistent = true,
        CancellationToken cancellationToken = default);
}
