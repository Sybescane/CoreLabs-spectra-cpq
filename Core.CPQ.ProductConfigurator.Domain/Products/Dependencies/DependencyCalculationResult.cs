namespace Core.CPQ.ProductConfigurator.Domain.Products.Dependencies;

public sealed record DependencyCalculationResult(
    bool IsSuccess,
    int Quantity,
    string? Error)
{
    public static DependencyCalculationResult Success(int quantity)
    {
        return new DependencyCalculationResult(true, quantity, null);
    }

    public static DependencyCalculationResult Fail(string error)
    {
        return new DependencyCalculationResult(false, 0, error);
    }
}
