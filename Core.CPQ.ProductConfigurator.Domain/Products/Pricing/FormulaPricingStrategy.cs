using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed class FormulaPricingStrategy(IFormulaEvaluator formulaEvaluator) : IProductPricingStrategy
{
    public PricingMode Mode => PricingMode.Formula;

    public PricingCalculationResult Calculate(PricingCalculationContext context)
    {
        var formula = context.Pricing.UnitPriceFormula;
        var basePrice = context.Pricing.BasePrice;

        if (string.IsNullOrWhiteSpace(formula))
        {
            var total = basePrice * context.Quantity;
            return PricingCalculationResult.Success(basePrice, total);
        }

        var variables = context.FormulaVariables;
        var missing = MissingVariableDetector.Detect(formula, variables);

        if (missing.Length > 0)
            return PricingCalculationResult.Fail(
                $"Недостаточно данных для расчёта: {string.Join(", ", missing)}");

        var eval = formulaEvaluator.Evaluate(formula, variables);

        if (!eval.IsSuccess)
        {
            return PricingCalculationResult.Fail(
                string.IsNullOrWhiteSpace(eval.Error)
                    ? "Ошибка расчёта: не удалось вычислить выражение."
                    : $"Ошибка расчёта: {eval.Error}");
        }

        var unitPrice = eval.Value;

        if (double.IsNaN(unitPrice) || double.IsInfinity(unitPrice))
            return PricingCalculationResult.Fail("Ошибка расчёта: некорректный результат.");

        if (unitPrice < 0)
            unitPrice = 0;

        var totalPrice = unitPrice * context.Quantity;

        if (double.IsNaN(totalPrice) || double.IsInfinity(totalPrice))
            return PricingCalculationResult.Fail("Ошибка расчёта: некорректная итоговая стоимость.");

        return PricingCalculationResult.Success(unitPrice, totalPrice);
    }
}
