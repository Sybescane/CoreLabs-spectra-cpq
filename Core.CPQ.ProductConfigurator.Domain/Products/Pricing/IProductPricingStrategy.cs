namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public interface IProductPricingStrategy
{
    PricingMode Mode { get; }

    PricingCalculationResult Calculate(PricingCalculationContext context);
}
