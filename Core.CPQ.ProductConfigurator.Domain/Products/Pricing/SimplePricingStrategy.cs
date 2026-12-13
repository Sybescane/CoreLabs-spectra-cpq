namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed class SimplePricingStrategy : IProductPricingStrategy
{
    public PricingMode Mode => PricingMode.Simple;

    public PricingCalculationResult Calculate(PricingCalculationContext context)
    {
        var unitPrice = context.Pricing.BasePrice;
        var total = unitPrice * context.Quantity;

        return PricingCalculationResult.Success(unitPrice, total);
    }
}
