using Core.CPQ.Framework.Bus.RabbitMq.Messages;

namespace Core.CPQ.Framework.Bus.RabbitMq.Services;

internal sealed class RabbitPublisher(IRabbitMQService bus) : IRabbitPublisher
{
    public Task PublishAsync<TMessage>(
        TMessage message,
        Action<RabbitPublishOptions> configure,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        ArgumentNullException.ThrowIfNull(configure);

        var options = new RabbitPublishOptions();
        if (message is RabbitMqMessage rabbitMessage)
        {
            options.MessageId = rabbitMessage.MessageId;
            options.CorrelationId = rabbitMessage.CorrelationId;
        }

        configure(options);

        if (string.IsNullOrWhiteSpace(options.RoutingKey))
            throw new InvalidOperationException("RabbitMQ publish routing key is required.");

        return bus.PublishAsync(
            options.Exchange,
            options.RoutingKey,
            message,
            options.MessageId?.ToString("D"),
            options.CorrelationId?.ToString("D"),
            options.Headers,
            options.Persistent,
            cancellationToken);
    }
}
