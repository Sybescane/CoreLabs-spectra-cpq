using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products.Pricing;

public class FormulaPricingStrategyTests
{
    [Fact]
    public void Calculate_WithoutFormula_UsesBasePrice()
    {
        var strategy = new FormulaPricingStrategy(new FormulaEvaluator());
        var context = CreateContext(
            new ProductPricing(12, null, PricingMode.Formula),
            quantity: 3);

        var result = strategy.Calculate(context);

        Assert.Equal(PricingMode.Formula, strategy.Mode);
        Assert.True(result.IsCalculated);
        Assert.Equal(12, result.UnitPrice);
        Assert.Equal(36, result.TotalPrice);
    }

    [Fact]
    public void Calculate_WithFormula_UsesFormulaVariables()
    {
        var strategy = new FormulaPricingStrategy(new FormulaEvaluator());
        var context = CreateContext(
            new ProductPricing(10, "basePrice + width", PricingMode.Formula),
            quantity: 2,
            FormulaVariables.Empty.With("width", 5));

        var result = strategy.Calculate(context);

        Assert.True(result.IsCalculated);
        Assert.Equal(15, result.UnitPrice);
        Assert.Equal(30, result.TotalPrice);
    }

    [Fact]
    public void Calculate_WithMissingVariables_ReturnsFailure()
    {
        var strategy = new FormulaPricingStrategy(new FormulaEvaluator());
        var context = CreateContext(
            new ProductPricing(10, "basePrice + width", PricingMode.Formula),
            quantity: 2);

        var result = strategy.Calculate(context);

        Assert.False(result.IsCalculated);
        Assert.Equal("Недостаточно данных для расчёта: width", result.Message);
    }

    [Fact]
    public void Calculate_WithEvaluatorFailure_ReturnsFailure()
    {
        var strategy = new FormulaPricingStrategy(new FixedFormulaEvaluator(
            FormulaEvaluationResult.Fail("bad expression")));
        var context = CreateContext(
            new ProductPricing(10, "basePrice + 1", PricingMode.Formula),
            quantity: 2);

        var result = strategy.Calculate(context);

        Assert.False(result.IsCalculated);
        Assert.Equal("Ошибка расчёта: bad expression", result.Message);
    }

    [Fact]
    public void Calculate_WithEvaluatorFailureWithoutError_ReturnsFallbackFailure()
    {
        var strategy = new FormulaPricingStrategy(new FixedFormulaEvaluator(
            FormulaEvaluationResult.Fail("")));
        var context = CreateContext(
            new ProductPricing(10, "basePrice + 1", PricingMode.Formula),
            quantity: 2);

        var result = strategy.Calculate(context);

        Assert.False(result.IsCalculated);
        Assert.Equal("Ошибка расчёта: не удалось вычислить выражение.", result.Message);
    }

    [Fact]
    public void Calculate_WithNegativeUnitPrice_ClampsUnitPriceToZero()
    {
        var strategy = new FormulaPricingStrategy(new FormulaEvaluator());
        var context = CreateContext(
            new ProductPricing(10, "-5", PricingMode.Formula),
            quantity: 2);

        var result = strategy.Calculate(context);

        Assert.True(result.IsCalculated);
        Assert.Equal(0, result.UnitPrice);
        Assert.Equal(0, result.TotalPrice);
    }

    [Fact]
    public void Calculate_WithInvalidUnitPrice_ReturnsFailure()
    {
        var strategy = new FormulaPricingStrategy(new FixedFormulaEvaluator(
            FormulaEvaluationResult.Success(double.PositiveInfinity)));
        var context = CreateContext(
            new ProductPricing(10, "basePrice + 1", PricingMode.Formula),
            quantity: 2);

        var result = strategy.Calculate(context);

        Assert.False(result.IsCalculated);
        Assert.Equal("Ошибка расчёта: некорректный результат.", result.Message);
    }

    private static PricingCalculationContext CreateContext(
        ProductPricing pricing,
        int quantity,
        FormulaVariables? variables = null)
    {
        return new PricingCalculationContext(
            pricing,
            quantity,
            variables ?? FormulaVariables.Empty);
    }

    private sealed class FixedFormulaEvaluator(FormulaEvaluationResult result) : IFormulaEvaluator
    {
        public FormulaEvaluationResult Evaluate(
            string formula,
            FormulaVariables variables)
        {
            return result;
        }
    }
}
