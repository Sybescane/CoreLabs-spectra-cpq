using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products.Pricing;

public class ProductPricingStrategyTests
{
    [Fact]
    public void SimplePricingStrategy_CalculatesBasePriceTimesQuantity()
    {
        var strategy = new SimplePricingStrategy();
        var context = CreateContext(
            new ProductPricing(25, null, PricingMode.Simple),
            quantity: 4);

        var result = strategy.Calculate(context);

        Assert.Equal(PricingMode.Simple, strategy.Mode);
        Assert.True(result.IsCalculated);
        Assert.Equal(25, result.UnitPrice);
        Assert.Equal(100, result.TotalPrice);
        Assert.Null(result.Message);
        Assert.Null(result.Packaging);
    }

    [Fact]
    public void PackagingOptimizedPricingStrategy_WithNonPositiveQuantity_ReturnsZero()
    {
        var strategy = new PackagingOptimizedPricingStrategy();
        var context = CreateContext(
            new ProductPricing(
                0,
                null,
                PricingMode.PackagingOptimized,
                [ProductUnitOption.Create(10, 120)]),
            quantity: 0);

        var result = strategy.Calculate(context);

        Assert.Equal(PricingMode.PackagingOptimized, strategy.Mode);
        Assert.True(result.IsCalculated);
        Assert.Equal(0, result.UnitPrice);
        Assert.Equal(0, result.TotalPrice);
        Assert.Null(result.Packaging);
    }

    [Fact]
    public void PackagingOptimizedPricingStrategy_WithoutOptions_ReturnsFailure()
    {
        var strategy = new PackagingOptimizedPricingStrategy();
        var context = CreateContext(
            new ProductPricing(0, null, PricingMode.PackagingOptimized),
            quantity: 5);

        var result = strategy.Calculate(context);

        Assert.False(result.IsCalculated);
        Assert.Equal("Нет вариантов упаковки.", result.Message);
    }

    [Fact]
    public void PackagingOptimizedPricingStrategy_SelectsCheapestCombinationCoveringRequiredUnits()
    {
        var strategy = new PackagingOptimizedPricingStrategy();
        var pricing = new ProductPricing(
            0,
            null,
            PricingMode.PackagingOptimized,
            [
                ProductUnitOption.Create(4, 50),
                ProductUnitOption.Create(7, 75)
            ]);
        var context = CreateContext(pricing, quantity: 10);

        var result = strategy.Calculate(context);

        Assert.True(result.IsCalculated);
        Assert.Equal(12.5, result.UnitPrice);
        Assert.Equal(125, result.TotalPrice);

        Assert.NotNull(result.Packaging);
        var packaging = result.Packaging!;
        Assert.Contains(packaging, x => x.UnitsPerPack == 4 && x.PackPrice == 50 && x.PacksCount == 1);
        Assert.Contains(packaging, x => x.UnitsPerPack == 7 && x.PackPrice == 75 && x.PacksCount == 1);
        Assert.Equal(11, packaging.Sum(x => x.TotalUnits));
        Assert.Equal(125, packaging.Sum(x => x.TotalPrice));
    }

    [Fact]
    public void ProductPriceCalculator_WithKnownStrategy_DelegatesToStrategy()
    {
        var calculator = new ProductPriceCalculator([new SimplePricingStrategy()]);
        var context = CreateContext(
            new ProductPricing(10, null, PricingMode.Simple),
            quantity: 3);

        var result = calculator.TryCalculate(context);

        Assert.True(result.IsCalculated);
        Assert.Equal(10, result.UnitPrice);
        Assert.Equal(30, result.TotalPrice);
    }

    [Fact]
    public void ProductPriceCalculator_WithUnknownStrategy_ReturnsFailure()
    {
        var calculator = new ProductPriceCalculator([]);
        var context = CreateContext(
            new ProductPricing(10, null, PricingMode.Simple),
            quantity: 3);

        var result = calculator.TryCalculate(context);

        Assert.False(result.IsCalculated);
        Assert.Equal("Неизвестный режим расчёта.", result.Message);
    }

    [Fact]
    public void PricingCalculationContext_FormulaVariables_AddsBaseVariables()
    {
        var variables = FormulaVariables.Empty.With("custom", 42);
        var pricing = new ProductPricing(25, null, PricingMode.Simple);
        var context = new PricingCalculationContext(pricing, Quantity: 4, variables);

        Assert.True(context.FormulaVariables.TryGet("custom", out var custom));
        Assert.True(context.FormulaVariables.TryGet("quantity", out var quantity));
        Assert.True(context.FormulaVariables.TryGet("basePrice", out var basePrice));
        Assert.Equal(42, custom);
        Assert.Equal(4, quantity);
        Assert.Equal(25d, basePrice);
    }

    private static PricingCalculationContext CreateContext(
        ProductPricing pricing,
        int quantity)
    {
        return new PricingCalculationContext(
            pricing,
            quantity,
            FormulaVariables.Empty);
    }
}
