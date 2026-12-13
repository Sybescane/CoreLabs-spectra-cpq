namespace Core.CPQ.ProductConfigurator.Contract.Dto.Orders;

public record AvailableStatusTransitionsResponse
{
    public required string  Id  { get; init; }
    public required string Name { get; init; }
    public required string Color  { get; init; }
    public required bool IsFinal { get; init; }
}