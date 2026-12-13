namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public static class MissingVariableDetector
{
    public static string[] Detect(
        string formula,
        FormulaVariables variables)
    {
        return FormulaTokenPolicy.GetIdentifiers(formula)
            .Where(id => !variables.TryGet(id, out var value) || value is null)
            .ToArray();
    }
}
