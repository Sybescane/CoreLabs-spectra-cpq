namespace Core.CPQ.Framework.Bus.RabbitMq.Consumers;

internal sealed class RabbitConsumerRegistration<TMessage, TConsumer>
    where TConsumer : class, IRabbitMessageConsumer<TMessage>
{
    public RabbitConsumerRegistration(RabbitConsumerOptions options)
    {
        Options = options;
    }

    public RabbitConsumerOptions Options { get; }
}
