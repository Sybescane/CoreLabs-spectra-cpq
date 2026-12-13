namespace Core.CPQ.Framework.Bus.RabbitMq.Services;

public sealed class RabbitPublishOptions
{
    public string Exchange { get; set; } = string.Empty;

    public string RoutingKey { get; set; } = string.Empty;

    public bool Persistent { get; set; } = true;

    public Guid? MessageId { get; set; }

    public Guid? CorrelationId { get; set; }

    public Dictionary<string, object?> Headers { get; } = [];
}
