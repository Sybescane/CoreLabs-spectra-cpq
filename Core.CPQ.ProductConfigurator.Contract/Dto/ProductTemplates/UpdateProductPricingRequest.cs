using Core.CPQ.ProductConfigurator.Contract.Models.Enums;

namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;

public record UpdateProductUnitOption(
    int UnitsPerPack,
    double PackPrice
);

public record ProductUnitOptionRequestDto
{
    public int UnitsPerPack { get; init; }

    public double PackPrice { get; init; }
}

public record UpdateProductPricingRequest(
    PricingModeRequest PricingMode,
    double BasePrice,
    string? UnitPriceFormula,
    List<ProductUnitOptionRequestDto> UnitOptions
);
