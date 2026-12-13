using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Calculation;

public sealed record ProductCalculationResult(
    Product Product,
    ProductTemplate Template,
    IReadOnlyCollection<FieldValue> FieldValues,
    PricingCalculationResult Price,
    IReadOnlyCollection<RelatedProductCalculationResult> RelatedProducts);
