using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products;

public class ProductUnitOptionTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<ProductUnitOption>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesUnitOption()
    {
        var option = ProductUnitOption.Create(12, 240);

        Assert.NotEqual(Guid.Empty, option.Id);
        Assert.Equal(12, option.UnitsPerPack);
        Assert.Equal(240, option.PackPrice);
    }

    [Fact]
    public void Constructor_WithEmptyId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new ProductUnitOption(Guid.Empty, 12, 240));

        Assert.Equal("id", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithNonPositiveUnitsPerPack_ThrowsArgumentException(int unitsPerPack)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            ProductUnitOption.Create(unitsPerPack, 240));

        Assert.Equal("unitsPerPack", ex.ParamName);
    }

    [Fact]
    public void Create_WithNegativePackPrice_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            ProductUnitOption.Create(12, -1));

        Assert.Equal("packPrice", ex.ParamName);
    }

    [Fact]
    public void ChangeUnitsPerPack_WithValidValue_UpdatesUnitsPerPack()
    {
        var option = ProductUnitOption.Create(12, 240);

        option.ChangeUnitsPerPack(24);

        Assert.Equal(24, option.UnitsPerPack);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ChangeUnitsPerPack_WithNonPositiveValue_ThrowsArgumentException(int unitsPerPack)
    {
        var option = ProductUnitOption.Create(12, 240);

        var ex = Assert.Throws<ArgumentException>(() =>
            option.ChangeUnitsPerPack(unitsPerPack));

        Assert.Equal("unitsPerPack", ex.ParamName);
    }

    [Fact]
    public void ChangePackPrice_WithValidValue_UpdatesPackPrice()
    {
        var option = ProductUnitOption.Create(12, 240);

        option.ChangePackPrice(300);

        Assert.Equal(300, option.PackPrice);
    }

    [Fact]
    public void ChangePackPrice_WithNegativeValue_ThrowsArgumentException()
    {
        var option = ProductUnitOption.Create(12, 240);

        var ex = Assert.Throws<ArgumentException>(() =>
            option.ChangePackPrice(-1));

        Assert.Equal("packPrice", ex.ParamName);
    }
}
