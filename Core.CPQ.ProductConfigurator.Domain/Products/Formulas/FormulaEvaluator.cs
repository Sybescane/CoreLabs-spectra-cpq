using System.Globalization;
using NCalc;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public sealed class FormulaEvaluator : IFormulaEvaluator
{
    public FormulaEvaluationResult Evaluate(
        string formula,
        FormulaVariables variables)
    {
        if (string.IsNullOrWhiteSpace(formula))
            return FormulaEvaluationResult.Empty;

        try
        {
            var expr = new Expression(formula, EvaluateOptions.IgnoreCase);

            expr.EvaluateParameter += (parameterName, args) =>
            {
                if (variables.TryGet(parameterName, out var val))
                    args.Result = val;
            };

            var raw = expr.Evaluate();
            var number = Convert.ToDouble(raw, CultureInfo.InvariantCulture);

            if (double.IsNaN(number) || double.IsInfinity(number))
                return FormulaEvaluationResult.Fail("Некорректный результат вычисления");

            return FormulaEvaluationResult.Success(number);
        }
        catch (Exception e)
        {
            return FormulaEvaluationResult.Fail(e.Message);
        }
    }
}
