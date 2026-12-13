using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products;

public class ProductPricingTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<ProductPricing>();
    }

    [Fact]
    public void Create_ReturnsDefaultSimplePricing()
    {
        var pricing = ProductPricing.Create();

        Assert.Equal(0, pricing.BasePrice);
        Assert.Null(pricing.UnitPriceFormula);
        Assert.Equal(PricingMode.Simple, pricing.PricingMode);
        Assert.Empty(pricing.UnitOptions);
    }

    [Fact]
    public void Constructor_WithNegativeBasePrice_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new ProductPricing(-1, null, PricingMode.Simple));

        Assert.Equal("basePrice", ex.ParamName);
    }

    [Fact]
    public void Constructor_WithUnitOptions_AddsUnitOptions()
    {
        var first = ProductUnitOption.Create(10, 120);
        var second = ProductUnitOption.Create(20, 200);

        var pricing = new ProductPricing(
            100,
            null,
            PricingMode.PackagingOptimized,
            [first, second]);

        Assert.Equal([first, second], pricing.UnitOptions);
    }

    [Fact]
    public void Constructor_TrimsFormula()
    {
        var pricing = new ProductPricing(100, " quantity * basePrice ", PricingMode.Formula);

        Assert.Equal("quantity * basePrice", pricing.UnitPriceFormula);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithBlankFormula_SetsFormulaToNull(string? formula)
    {
        var pricing = new ProductPricing(100, formula, PricingMode.Formula);

        Assert.Null(pricing.UnitPriceFormula);
    }

    [Fact]
    public void ChangeBasePrice_WithValidValue_UpdatesBasePrice()
    {
        var pricing = ProductPricing.Create();

        pricing.ChangeBasePrice(150);

        Assert.Equal(150, pricing.BasePrice);
    }

    [Fact]
    public void ChangeBasePrice_WithNegativeValue_ThrowsArgumentException()
    {
        var pricing = ProductPricing.Create();

        var ex = Assert.Throws<ArgumentException>(() =>
            pricing.ChangeBasePrice(-1));

        Assert.Equal("basePrice", ex.ParamName);
    }

    [Fact]
    public void ChangeFormula_WithValue_TrimsFormula()
    {
        var pricing = ProductPricing.Create();

        pricing.ChangeFormula(" basePrice * 2 ");

        Assert.Equal("basePrice * 2", pricing.UnitPriceFormula);
    }

    [Fact]
    public void ChangeFormula_WithBlankValue_SetsFormulaToNull()
    {
        var pricing = new ProductPricing(100, "basePrice * 2", PricingMode.Formula);

        pricing.ChangeFormula(" ");

        Assert.Null(pricing.UnitPriceFormula);
    }

    [Fact]
    public void ChangePricingMode_UpdatesPricingMode()
    {
        var pricing = ProductPricing.Create();

        pricing.ChangePricingMode(PricingMode.PackagingOptimized);

        Assert.Equal(PricingMode.PackagingOptimized, pricing.PricingMode);
    }

    [Fact]
    public void AddUnitOption_AddsUnitOption()
    {
        var pricing = ProductPricing.Create();

        pricing.AddUnitOption(10, 120);

        var option = Assert.Single(pricing.UnitOptions);
        Assert.Equal(10, option.UnitsPerPack);
        Assert.Equal(120, option.PackPrice);
    }

    [Fact]
    public void RemoveUnitOption_RemovesExistingUnitOption()
    {
        var pricing = ProductPricing.Create();
        pricing.AddUnitOption(10, 120);
        var option = Assert.Single(pricing.UnitOptions);

        pricing.RemoveUnitOption(option.Id);

        Assert.Empty(pricing.UnitOptions);
    }

    [Fact]
    public void RemoveUnitOption_WithUnknownOptionId_ThrowsInvalidOperationException()
    {
        var pricing = ProductPricing.Create();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            pricing.RemoveUnitOption(Guid.NewGuid()));

        Assert.Equal("Unit option not found", ex.Message);
    }
}
