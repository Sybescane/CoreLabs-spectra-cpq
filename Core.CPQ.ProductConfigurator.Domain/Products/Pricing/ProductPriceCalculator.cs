namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed class ProductPriceCalculator
{
    private readonly Dictionary<PricingMode, IProductPricingStrategy> _strategies;

    public ProductPriceCalculator(IEnumerable<IProductPricingStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(x => x.Mode);
    }

    public PricingCalculationResult TryCalculate(PricingCalculationContext context)
    {
        return _strategies.TryGetValue(context.Pricing.PricingMode, out var strategy)
            ? strategy.Calculate(context)
            : PricingCalculationResult.Fail("Неизвестный режим расчёта.");
    }
}
