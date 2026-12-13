namespace Core.CPQ.ProductConfigurator.Domain.Products.Calculation;

public sealed record ProductSetCalculationResult(
    IReadOnlyCollection<ProductCalculationResult> Products);
