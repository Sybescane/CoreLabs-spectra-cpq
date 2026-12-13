namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;

public record ProductTemplateShortResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required Guid CategoryId { get; init; }
    public required string CategoryName { get; init; }
}