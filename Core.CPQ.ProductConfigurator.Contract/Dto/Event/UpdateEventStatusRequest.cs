namespace Core.CPQ.ProductConfigurator.Contract.Dto.Event;

public record UpdateEventStatusRequest
{
    public required Guid TargetStatusId { get; init; }
}