using Core.CPQ.ProductConfigurator.Application.Models;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;

public record class ProductTemplateResponse
{
    public required Guid Id { get; init; }
    public required Guid CategoryId { get; init; }
    public required Guid CompanyId { get; init; }
    public required string Name { get; init; } = null!;
    public ProductPricingDto Pricing { get; init; } = new();
    public List<FieldDefinitionDto> Fields { get; init; } = [];
    public List<ProductDependencyRuleResponse> DependencyRules { get; init; } = [];
}
    
public record ProductUnitOptionDto
{
    public int UnitsPerPack { get; init; }

    public double PackPrice { get; init; }
}

public record ProductPricingDto
{
    public PricingMode PricingMode { get; init; } = PricingMode.Simple;

    public double BasePrice { get; init; } = 0;

    public string? UnitPriceFormula { get; init; }

    public List<ProductUnitOptionDto> UnitOptions { get; init; } = new();
}
