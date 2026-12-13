using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class ProductPricingDefinitionEntity
{
    public double BasePrice { get; set; }

    public string? UnitPriceFormula { get; set; }

    public PricingMode PricingMode { get; set; }

    public List<ProductUnitOptionEntity> UnitOptions { get; set; } = [];
}

public class ProductUnitOptionEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public int UnitsPerPack { get; set; }

    public double PackPrice { get; set; }
}