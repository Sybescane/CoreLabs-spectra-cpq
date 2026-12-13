namespace Core.CPQ.Framework.Bus.RabbitMq.Consumers;

public sealed record RabbitConsumeContext(
    Guid MessageId,
    Guid? CorrelationId,
    string Queue,
    string RoutingKey,
    int Attempt,
    bool Redelivered,
    IReadOnlyDictionary<string, object?> Headers);
