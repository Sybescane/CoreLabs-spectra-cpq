namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed record PackagingBreakdownItem(
    int UnitsPerPack,
    double PackPrice,
    int PacksCount)
{
    public int TotalUnits => UnitsPerPack * PacksCount;

    public double TotalPrice => PacksCount * PackPrice;
}
