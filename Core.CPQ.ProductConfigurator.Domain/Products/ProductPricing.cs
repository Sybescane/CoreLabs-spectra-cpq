namespace Core.CPQ.ProductConfigurator.Domain.Products;

public sealed class ProductPricing
{
    private readonly List<ProductUnitOption> _unitOptions = [];

    private ProductPricing()
    {
    }

    public ProductPricing(
        double basePrice,
        string? unitPriceFormula,
        PricingMode pricingMode,
        IEnumerable<ProductUnitOption>? unitOptions = null)
    {
        if (basePrice < 0)
            throw new ArgumentException("Base price cannot be negative", nameof(basePrice));

        BasePrice = basePrice;
        UnitPriceFormula = string.IsNullOrWhiteSpace(unitPriceFormula)
            ? null
            : unitPriceFormula.Trim();
        PricingMode = pricingMode;

        if (unitOptions is not null)
            _unitOptions.AddRange(unitOptions);
    }

    public double BasePrice { get; private set; }

    public string? UnitPriceFormula { get; private set; }

    public PricingMode PricingMode { get; private set; }

    public IReadOnlyCollection<ProductUnitOption> UnitOptions => _unitOptions;

    public static ProductPricing Create()
    {
        return new ProductPricing(
            basePrice: 0,
            unitPriceFormula: null,
            pricingMode: PricingMode.Simple,
            unitOptions: []);
    }

    public void ChangeBasePrice(double basePrice)
    {
        if (basePrice < 0)
            throw new ArgumentException("Base price cannot be negative", nameof(basePrice));

        BasePrice = basePrice;
    }

    public void ChangeFormula(string? formula)
    {
        UnitPriceFormula = string.IsNullOrWhiteSpace(formula)
            ? null
            : formula.Trim();
    }

    public void ChangePricingMode(PricingMode pricingMode)
    {
        PricingMode = pricingMode;
    }

    public void AddUnitOption(int unitsPerPack, double packPrice)
    {
        var option = ProductUnitOption.Create(unitsPerPack, packPrice);

        _unitOptions.Add(option);
    }

    public void RemoveUnitOption(Guid optionId)
    {
        var option = _unitOptions.FirstOrDefault(x => x.Id == optionId);

        if (option is null)
            throw new InvalidOperationException("Unit option not found");

        _unitOptions.Remove(option);
    }
}