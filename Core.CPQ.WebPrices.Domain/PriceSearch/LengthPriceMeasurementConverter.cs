namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Converter цен между единицами длины, например руб/км в руб/м.
/// </summary>
public sealed class LengthPriceMeasurementConverter : IPriceMeasurementConverter
{
    private static readonly IReadOnlyDictionary<string, decimal> UnitSizeInMeters =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["м"] = 1m,
            ["км"] = 1000m
        };

    /// <summary>
    /// Выполняет операцию Can Convert.
    /// </summary>
    public bool CanConvert(PriceMeasurement source, string targetUnit)
    {
        return UnitSizeInMeters.ContainsKey(source.Unit) &&
               UnitSizeInMeters.ContainsKey(targetUnit);
    }

    /// <summary>
    /// Конвертирует цену в целевую единицу длины.
    /// </summary>
    public PriceMeasurementConversion Convert(PriceMeasurement source, string targetUnit)
    {
        if (!CanConvert(source, targetUnit))
            throw new InvalidOperationException($"Price unit '{source.Unit}' cannot be converted to '{targetUnit}'.");

        var sourceUnitSize = UnitSizeInMeters[source.Unit];
        var targetUnitSize = UnitSizeInMeters[targetUnit];
        var factor = targetUnitSize / sourceUnitSize;
        var result = source with
        {
            Amount = Math.Round(source.Amount * factor, 2, MidpointRounding.AwayFromZero),
            Unit = targetUnit
        };

        return new PriceMeasurementConversion(source, result, factor);
    }
}
