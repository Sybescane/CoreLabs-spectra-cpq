namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Реестр converter-ов цены между единицами измерения.
/// </summary>
public sealed class PriceMeasurementConverterRegistry(IEnumerable<IPriceMeasurementConverter> converters)
{
    private readonly IReadOnlyCollection<IPriceMeasurementConverter> _converters = converters.ToArray();

    /// <summary>
    /// Конвертирует цену при наличии подходящего converter-а, иначе возвращает исходное значение.
    /// </summary>
    public PriceMeasurementConversion ConvertOrOriginal(PriceMeasurement source, string? targetUnit)
    {
        if (string.IsNullOrWhiteSpace(targetUnit) ||
            string.Equals(source.Unit, targetUnit, StringComparison.OrdinalIgnoreCase))
        {
            return new PriceMeasurementConversion(source, source, null);
        }

        var converter = _converters.FirstOrDefault(x => x.CanConvert(source, targetUnit));
        return converter is null
            ? new PriceMeasurementConversion(source, source, null)
            : converter.Convert(source, targetUnit);
    }
}
