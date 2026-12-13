namespace Core.CPQ.ProductConfigurator.Contract.Dto.Event;

public record EventFieldDataResponse
{
    public required Guid FieldId { get; init; }
    public required string Key { get; init; }
    public object? Value { get; init; }
}
