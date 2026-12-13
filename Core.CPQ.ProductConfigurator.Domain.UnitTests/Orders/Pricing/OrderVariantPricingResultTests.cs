using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders.Pricing;

public class OrderVariantPricingResultTests
{
    [Fact]
    public void Constructor_WithValues_CreatesResult()
    {
        var productResult = PricingTestData.ProductResult(totalPrice: 120);

        var result = new OrderVariantPricingResult(
            TestIds.VariantId,
            IsPriority: true,
            [productResult],
            TotalAmount: 120);

        Assert.Equal(TestIds.VariantId, result.VariantId);
        Assert.True(result.IsPriority);
        Assert.Equal([productResult], result.Products);
        Assert.Equal(120, result.TotalAmount);
    }

    [Fact]
    public void RecordEquality_WithSameValues_ReturnsEqual()
    {
        var products = new[] { PricingTestData.ProductResult(totalPrice: 120) };
        var first = new OrderVariantPricingResult(TestIds.VariantId, true, products, 120);
        var second = new OrderVariantPricingResult(TestIds.VariantId, true, products, 120);

        Assert.Equal(first, second);
    }

    [Fact]
    public void WithExpression_ChangesSelectedValue()
    {
        var result = new OrderVariantPricingResult(
            TestIds.VariantId,
            IsPriority: true,
            [],
            TotalAmount: 120);

        var copy = result with { TotalAmount = 150 };

        Assert.Equal(TestIds.VariantId, copy.VariantId);
        Assert.True(copy.IsPriority);
        Assert.Empty(copy.Products);
        Assert.Equal(150, copy.TotalAmount);
    }
}
