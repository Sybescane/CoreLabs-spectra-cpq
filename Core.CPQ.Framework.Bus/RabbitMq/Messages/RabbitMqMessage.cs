namespace Core.CPQ.Framework.Bus.RabbitMq.Messages;

public abstract record RabbitMqMessage
{
    protected RabbitMqMessage()
    {
        MessageId = Guid.NewGuid();
        CorrelationId = MessageId;
    }

    public Guid MessageId { get; init; }

    public Guid CorrelationId { get; init; }
}
