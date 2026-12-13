namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed record PricingVariableDefinition(
    string Key,
    string Label,
    string Group,
    string? Description);
