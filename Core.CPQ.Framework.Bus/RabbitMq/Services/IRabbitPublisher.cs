namespace Core.CPQ.Framework.Bus.RabbitMq.Services;

public interface IRabbitPublisher
{
    Task PublishAsync<TMessage>(
        TMessage message,
        Action<RabbitPublishOptions> configure,
        CancellationToken cancellationToken = default);
}
