namespace Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;

public sealed record OrderVariantPricingResult(
    Guid VariantId,
    bool IsPriority,
    IReadOnlyCollection<OrderVariantProductPricingResult> Products,
    double TotalAmount);
