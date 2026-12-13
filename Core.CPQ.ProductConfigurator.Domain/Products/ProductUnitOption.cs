namespace Core.CPQ.ProductConfigurator.Domain.Products;

public sealed class ProductUnitOption
{
    private ProductUnitOption()
    {
    }

    public ProductUnitOption(
        Guid id,
        int unitsPerPack,
        double packPrice)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Unit option id is empty", nameof(id));

        if (unitsPerPack <= 0)
            throw new ArgumentException("Units per pack must be greater than zero", nameof(unitsPerPack));

        if (packPrice < 0)
            throw new ArgumentException("Pack price cannot be negative", nameof(packPrice));

        Id = id;
        UnitsPerPack = unitsPerPack;
        PackPrice = packPrice;
    }

    public Guid Id { get; private set; }

    public int UnitsPerPack { get; private set; }

    public double PackPrice { get; private set; }

    public static ProductUnitOption Create(
        int unitsPerPack,
        double packPrice)
    {
        return new ProductUnitOption(
            id: Guid.NewGuid(),
            unitsPerPack: unitsPerPack,
            packPrice: packPrice);
    }

    public void ChangeUnitsPerPack(int unitsPerPack)
    {
        if (unitsPerPack <= 0)
            throw new ArgumentException("Units per pack must be greater than zero", nameof(unitsPerPack));

        UnitsPerPack = unitsPerPack;
    }

    public void ChangePackPrice(double packPrice)
    {
        if (packPrice < 0)
            throw new ArgumentException("Pack price cannot be negative", nameof(packPrice));

        PackPrice = packPrice;
    }
}