using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.UnitTests.PriceSearch;

public sealed class PriceMeasurementConverterTests
{
    [Fact]
    public void LengthConverter_ConvertsPricePerKilometerToPricePerMeter()
    {
        var converter = new LengthPriceMeasurementConverter();
        var source = new PriceMeasurement(120000m, "RUB", "км");

        var conversion = converter.Convert(source, "м");

        Assert.Equal(120000m, conversion.Source.Amount);
        Assert.Equal("км", conversion.Source.Unit);
        Assert.Equal(120m, conversion.Result.Amount);
        Assert.Equal("м", conversion.Result.Unit);
        Assert.Equal(0.001m, conversion.ConversionFactor);
    }

    [Fact]
    public void Registry_ReturnsOriginalWhenNoConverterSupportsUnits()
    {
        var registry = new PriceMeasurementConverterRegistry([new LengthPriceMeasurementConverter()]);
        var source = new PriceMeasurement(500m, "RUB", "шт");

        var conversion = registry.ConvertOrOriginal(source, "упак");

        Assert.Same(source, conversion.Source);
        Assert.Same(source, conversion.Result);
        Assert.Null(conversion.ConversionFactor);
    }
}
