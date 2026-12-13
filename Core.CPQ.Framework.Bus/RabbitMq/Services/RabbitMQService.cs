using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace Core.CPQ.Framework.Bus.RabbitMq.Services;

internal sealed class RabbitMQService : IRabbitMQService, IAsyncDisposable
{
    private readonly IConnection _connection;
    private readonly ILogger<RabbitMQService> _logger;

    public RabbitMQService(
        IConnection connection,
        ILogger<RabbitMQService> logger)
    {
        _connection = connection;
        _logger = logger;
    }

    public async Task PublishAsync<T>(
        string exchange,
        string routingKey,
        T message,
        bool persistent = true)
    {
        await PublishAsync(
            exchange,
            routingKey,
            message,
            messageId: null,
            correlationId: null,
            headers: null,
            persistent,
            CancellationToken.None);
    }

    public Task PublishAsync<T>(
        string exchange,
        string routingKey,
        T message,
        string? messageId = null,
        string? correlationId = null,
        IReadOnlyDictionary<string, object?>? headers = null,
        bool persistent = true,
        CancellationToken cancellationToken = default)
    {
        var body = Serialize(message);
        return PublishBodyAsync(
            exchange,
            routingKey,
            body,
            messageId,
            correlationId,
            headers,
            persistent,
            cancellationToken);
    }

    public Task PublishJsonAsync(
        string exchange,
        string routingKey,
        string json,
        string? messageId = null,
        string? correlationId = null,
        IReadOnlyDictionary<string, object?>? headers = null,
        bool persistent = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(json);

        var body = Encoding.UTF8.GetBytes(json);
        return PublishBodyAsync(
            exchange,
            routingKey,
            body,
            messageId,
            correlationId,
            headers,
            persistent,
            cancellationToken);
    }

    private async Task PublishBodyAsync(
        string exchange,
        string routingKey,
        ReadOnlyMemory<byte> body,
        string? messageId,
        string? correlationId,
        IReadOnlyDictionary<string, object?>? headers,
        bool persistent,
        CancellationToken cancellationToken)
    {
        await using var channel = await _connection.CreateChannelAsync();

        var properties = new BasicProperties
        {
            ContentType = "application/json",
            Persistent = persistent,
            MessageId = messageId,
            CorrelationId = correlationId,
            Headers = headers is null ? null : new Dictionary<string, object?>(headers)
        };

        await channel.BasicPublishAsync(
            exchange: exchange,
            routingKey: routingKey,
            mandatory: true,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);

        _logger.LogInformation(
            "RabbitMQ message published. Exchange={Exchange}, RoutingKey={RoutingKey}, MessageId={MessageId}, CorrelationId={CorrelationId}",
            exchange,
            routingKey,
            messageId,
            correlationId);
    }

    private static byte[] Serialize<T>(T message)
        => Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

    public async ValueTask DisposeAsync()
    {
        if (_connection.IsOpen)
            await _connection.CloseAsync();
    }
}
