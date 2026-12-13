namespace Core.CPQ.Framework.Bus.RabbitMq.Consumers;

public interface IRabbitMessageConsumer<in TMessage>
{
    Task Consume(
        TMessage message,
        RabbitConsumeContext context,
        CancellationToken ct = default);
}
