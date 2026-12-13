using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.UnitTests.PriceSearch;

public sealed class PriceNormalizerTests
{
    [Theory]
    [InlineData("12 345,67 руб.", "12345.67")]
    [InlineData("12\u00a0345 ₽", "12345")]
    [InlineData("999.50", "999.50")]
    public void Parse_ExtractsDecimalPrice(string value, string expected)
    {
        var price = PriceNormalizer.Parse(value);

        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), price);
    }

}
