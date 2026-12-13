namespace Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;


public record UpdateEventTemplateStatusDto
{
    public required string Name { get; init; }
    public required string Color { get; init; }
    public required bool IsStarted { get; init; }
    public required bool IsFinal { get; init; }
}