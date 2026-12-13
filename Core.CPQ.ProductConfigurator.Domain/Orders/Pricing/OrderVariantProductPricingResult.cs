using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;

public sealed record OrderVariantProductPricingResult(
    Product Product,
    ProductTemplate Template,
    IReadOnlyCollection<FieldValue> FieldValues,
    PricingCalculationResult Price);
