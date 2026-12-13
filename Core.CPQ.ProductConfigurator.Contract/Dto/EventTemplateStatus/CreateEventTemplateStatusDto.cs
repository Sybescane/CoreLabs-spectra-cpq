namespace Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;

public record CreateEventTemplateStatusDto
{
    public required string Name { get; init; }
    public required string Color { get; init; }
    public bool IsStarted { get; init; }
    public bool IsFinal { get; init; }
}