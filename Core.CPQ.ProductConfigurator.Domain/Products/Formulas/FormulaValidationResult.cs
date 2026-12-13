namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public sealed record FormulaValidationResult(
    bool IsValid,
    IReadOnlyCollection<string> Errors)
{
    public static FormulaValidationResult Success { get; } = new(true, []);

    public static FormulaValidationResult Fail(params string[] errors)
    {
        return new FormulaValidationResult(false, errors);
    }
}
