namespace Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;

public enum ProductPriceSourceType
{
    Unknown = 0,
    CatalogFixedPrice = 1,
    FormulaCalculated = 2,
    PackagingOptimized = 3,
    ExternalProvider = 4,
    ImportedPrice = 5,
    HistoricalPrice = 6,
    ManualOverride = 7
}
