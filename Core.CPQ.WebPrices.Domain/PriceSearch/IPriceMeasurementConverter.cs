namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Контракт компонента WebPrices.
/// </summary>
public interface IPriceMeasurementConverter
{
    bool CanConvert(PriceMeasurement source, string targetUnit);

    PriceMeasurementConversion Convert(PriceMeasurement source, string targetUnit);
}
