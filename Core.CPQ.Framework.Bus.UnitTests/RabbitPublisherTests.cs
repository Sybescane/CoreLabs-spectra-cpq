using Core.CPQ.Framework.Bus.RabbitMq.Messages;
using Core.CPQ.Framework.Bus.RabbitMq.Services;

namespace Core.CPQ.Framework.Bus.UnitTests;

public sealed class RabbitPublisherTests
{
    [Fact]
    public async Task PublishAsync_ForRabbitMqMessage_ForwardsMessageMetadata()
    {
        var bus = new CapturingRabbitMqService();
        var publisher = new RabbitPublisher(bus);
        var message = new TestMessage("payload")
        {
            CorrelationId = Guid.NewGuid()
        };

        await publisher.PublishAsync(
            message,
            options =>
            {
                options.Exchange = "test.exchange";
                options.RoutingKey = "test.routing-key";
                options.Headers["x-test"] = "value";
            });

        Assert.Same(message, bus.Message);
        Assert.Equal("test.exchange", bus.Exchange);
        Assert.Equal("test.routing-key", bus.RoutingKey);
        Assert.Equal(message.MessageId.ToString("D"), bus.MessageId);
        Assert.Equal(message.CorrelationId.ToString("D"), bus.CorrelationId);
        Assert.True(bus.Persistent);
        Assert.Equal("value", bus.Headers?["x-test"]);
    }

    [Fact]
    public async Task PublishAsync_AllowsMetadataOverride()
    {
        var bus = new CapturingRabbitMqService();
        var publisher = new RabbitPublisher(bus);
        var message = new TestMessage("payload");
        var messageId = Guid.NewGuid();
        var correlationId = Guid.NewGuid();

        await publisher.PublishAsync(
            message,
            options =>
            {
                options.Exchange = "test.exchange";
                options.RoutingKey = "test.routing-key";
                options.MessageId = messageId;
                options.CorrelationId = correlationId;
                options.Persistent = false;
            });

        Assert.Equal(messageId.ToString("D"), bus.MessageId);
        Assert.Equal(correlationId.ToString("D"), bus.CorrelationId);
        Assert.False(bus.Persistent);
    }

    [Fact]
    public async Task PublishAsync_WhenRoutingKeyIsMissing_Throws()
    {
        var bus = new CapturingRabbitMqService();
        var publisher = new RabbitPublisher(bus);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => publisher.PublishAsync(new TestMessage("payload"), options => options.Exchange = "test.exchange"));
    }

    private sealed record TestMessage(string Value) : RabbitMqMessage;

    private sealed class CapturingRabbitMqService : IRabbitMQService
    {
        public string? Exchange { get; private set; }

        public string? RoutingKey { get; private set; }

        public object? Message { get; private set; }

        public string? MessageId { get; private set; }

        public string? CorrelationId { get; private set; }

        public IReadOnlyDictionary<string, object?>? Headers { get; private set; }

        public bool Persistent { get; private set; }

        public Task PublishAsync<T>(
            string exchange,
            string routingKey,
            T message,
            bool persistent = true)
        {
            return PublishAsync(
                exchange,
                routingKey,
                message,
                messageId: null,
                correlationId: null,
                headers: null,
                persistent);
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
            Exchange = exchange;
            RoutingKey = routingKey;
            Message = message;
            MessageId = messageId;
            CorrelationId = correlationId;
            Headers = headers;
            Persistent = persistent;

            return Task.CompletedTask;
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
            throw new NotSupportedException();
        }
    }
}
