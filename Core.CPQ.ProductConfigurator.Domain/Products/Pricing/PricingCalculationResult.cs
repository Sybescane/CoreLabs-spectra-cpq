namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed record PricingCalculationResult
{
    public bool IsCalculated { get; init; }

    public double? UnitPrice { get; init; }

    public double? TotalPrice { get; init; }

    public string? Message { get; init; }

    public IReadOnlyCollection<PackagingBreakdownItem>? Packaging { get; init; }

    public static PricingCalculationResult Success(
        double unitPrice,
        double totalPrice,
        IReadOnlyCollection<PackagingBreakdownItem>? packaging = null)
    {
        return new PricingCalculationResult
        {
            IsCalculated = true,
            UnitPrice = unitPrice,
            TotalPrice = totalPrice,
            Packaging = packaging
        };
    }

    public static PricingCalculationResult Fail(string message)
    {
        return new PricingCalculationResult
        {
            IsCalculated = false,
            Message = message
        };
    }
}
