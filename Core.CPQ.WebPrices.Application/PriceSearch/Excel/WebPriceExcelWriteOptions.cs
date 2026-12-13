namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Настройки поведения компонента WebPrices.
/// </summary>
public sealed record WebPriceExcelWriteOptions
{
    /// <summary>
    /// Имя листа Excel, куда writer записывает результаты WebPrices.
    /// </summary>
    public string ResultSheetName { get; init; } = "prices_results";
}
