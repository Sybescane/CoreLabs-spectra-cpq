namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Описывает цену, найденную или рассчитанную для конкретной единицы измерения.
/// </summary>
public sealed record PriceMeasurement(
    decimal Amount,
    string Currency,
    string Unit);
