namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public sealed record FormulaEvaluationResult(
    bool IsSuccess,
    double Value,
    string? Error)
{
    public static FormulaEvaluationResult Success(double value)
    {
        return new FormulaEvaluationResult(true, value, null);
    }

    public static FormulaEvaluationResult Fail(string error)
    {
        return new FormulaEvaluationResult(false, 0, error);
    }

    public static FormulaEvaluationResult Empty { get; } = new(false, 0, null);
}
