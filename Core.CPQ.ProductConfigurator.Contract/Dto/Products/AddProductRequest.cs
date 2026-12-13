namespace Core.CPQ.ProductConfigurator.Contract.Dto.Products;

public record AddProductRequest
{
    public required Guid ProductTemplateId { get; init; }
}