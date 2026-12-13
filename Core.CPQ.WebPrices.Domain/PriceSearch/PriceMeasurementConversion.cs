namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Результат конвертации цены из исходной единицы измерения в целевую.
/// </summary>
public sealed record PriceMeasurementConversion(
    PriceMeasurement Source,
    PriceMeasurement Result,
    decimal? ConversionFactor);
