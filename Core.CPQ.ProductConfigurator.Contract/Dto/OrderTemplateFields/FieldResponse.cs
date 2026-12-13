namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateFields;

public record FieldResponse
{
    public required Guid Id { get; init; }
    public required string Key { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public bool IsRequired { get; init; }
    public object? Config { get; init; }
}
