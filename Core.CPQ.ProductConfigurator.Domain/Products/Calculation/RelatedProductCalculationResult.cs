using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Calculation;

public sealed record RelatedProductCalculationResult(
    Guid RuleId,
    ProductTemplate Template,
    int Quantity,
    PricingCalculationResult Price);
