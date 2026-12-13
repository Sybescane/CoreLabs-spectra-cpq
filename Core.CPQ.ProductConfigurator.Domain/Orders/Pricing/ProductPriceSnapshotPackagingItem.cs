namespace Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;

public sealed class ProductPriceSnapshotPackagingItem
{
    private ProductPriceSnapshotPackagingItem()
    {
    }

    private ProductPriceSnapshotPackagingItem(
        int unitsPerPack,
        double packPrice,
        int packsCount)
    {
        if (unitsPerPack <= 0)
            throw new ArgumentException("Units per pack must be greater than zero", nameof(unitsPerPack));

        if (packsCount <= 0)
            throw new ArgumentException("Packs count must be greater than zero", nameof(packsCount));

        EnsurePriceIsValid(packPrice, nameof(packPrice));

        UnitsPerPack = unitsPerPack;
        PackPrice = packPrice;
        PacksCount = packsCount;
    }

    public int UnitsPerPack { get; private set; }

    public double PackPrice { get; private set; }

    public int PacksCount { get; private set; }

    public double TotalPrice => PackPrice * PacksCount;

    public static ProductPriceSnapshotPackagingItem Create(
        int unitsPerPack,
        double packPrice,
        int packsCount)
    {
        return new ProductPriceSnapshotPackagingItem(
            unitsPerPack,
            packPrice,
            packsCount);
    }

    private static void EnsurePriceIsValid(double value, string argumentName)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
            throw new ArgumentException("Price must be a non-negative finite number", argumentName);
    }
}
