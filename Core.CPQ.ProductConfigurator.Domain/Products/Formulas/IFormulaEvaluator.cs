namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public interface IFormulaEvaluator
{
    FormulaEvaluationResult Evaluate(
        string formula,
        FormulaVariables variables);
}
