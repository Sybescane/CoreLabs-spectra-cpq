using NCalc;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public sealed class FormulaSyntaxValidator : IFormulaSyntaxValidator
{
    public FormulaValidationResult ValidateSyntax(string formula)
    {
        try
        {
            _ = new Expression(formula, EvaluateOptions.IgnoreCase);
            return FormulaValidationResult.Success;
        }
        catch (Exception e)
        {
            return FormulaValidationResult.Fail($"Ошибка синтаксиса формулы: {e.Message}");
        }
    }
}
