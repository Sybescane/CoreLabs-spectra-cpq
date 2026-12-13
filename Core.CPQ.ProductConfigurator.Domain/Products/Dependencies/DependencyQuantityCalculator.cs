using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Dependencies;

public sealed class DependencyQuantityCalculator(IFormulaEvaluator formulaEvaluator)
{
    public DependencyCalculationResult EvaluateQuantity(
        ProductDependencyRule rule,
        FormulaVariables variables)
    {
        if (string.IsNullOrWhiteSpace(rule.QuantityFormula))
            return DependencyCalculationResult.Fail("Формула количества не задана.");

        if (!string.IsNullOrWhiteSpace(rule.ConditionFormula))
        {
            var conditionResult = EvaluateExpression(rule.ConditionFormula, variables);

            if (!conditionResult.IsSuccess)
                return conditionResult;

            if (conditionResult.Quantity <= 0)
                return DependencyCalculationResult.Success(0);
        }

        var quantityResult = EvaluateExpression(rule.QuantityFormula, variables);

        if (!quantityResult.IsSuccess)
            return quantityResult;

        return DependencyCalculationResult.Success(Math.Max(0, quantityResult.Quantity));
    }

    public DependencyCalculationResult EvaluateCondition(
        ProductDependencyRule rule,
        FormulaVariables variables)
    {
        return string.IsNullOrWhiteSpace(rule.ConditionFormula)
            ? DependencyCalculationResult.Success(1)
            : EvaluateExpression(rule.ConditionFormula, variables);
    }

    private DependencyCalculationResult EvaluateExpression(
        string formula,
        FormulaVariables variables)
    {
        var missing = MissingVariableDetector.Detect(formula, variables);

        if (missing.Length > 0)
            return DependencyCalculationResult.Fail($"Недостаточно данных: {string.Join(", ", missing)}");

        var result = formulaEvaluator.Evaluate(formula, variables);

        if (!result.IsSuccess)
            return DependencyCalculationResult.Fail(result.Error ?? "Ошибка расчёта формулы.");

        if (double.IsNaN(result.Value) || double.IsInfinity(result.Value))
            return DependencyCalculationResult.Fail("Некорректный результат формулы количества.");

        return DependencyCalculationResult.Success(Convert.ToInt32(result.Value));
    }
}
