using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed record PricingCalculationContext(
    ProductPricing Pricing,
    int Quantity,
    FormulaVariables Variables)
{
    public FormulaVariables FormulaVariables => Variables.WithBaseVariables(
        Quantity,
        Pricing.BasePrice);
}
