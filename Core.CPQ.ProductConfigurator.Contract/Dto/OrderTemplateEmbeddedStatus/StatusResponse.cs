namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;

public record StatusResponse
{
    public required Guid Id { get; init; }
    public required Guid TemplateId { get; init; }
    public required string Name { get; init; }
    public required string Color { get; init; }
    public bool IsStarted { get; init; }
    public bool IsFinal { get; init; }
    public List<string> Transitions { get; init; } = [];
}

