namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Настройки поведения компонента WebPrices.
/// </summary>
public sealed record WebPriceExcelReadOptions
{
    /// <summary>
    /// Название Excel-колонки, из которой берется товарный поисковый запрос.
    /// </summary>
    public string? ProductColumn { get; init; }
}
