namespace Core.CPQ.WebPrices.Application.PriceSearch.Providers;

/// <summary>
/// Перечисление состояний или режимов WebPrices.
/// </summary>
public enum WebPagePriceAvailability
{
    /// <summary>
    /// Метод или состояние не определены.
    /// </summary>
    Unknown = 0,
    /// <summary>
    /// На странице найдена числовая цена.
    /// </summary>
    NumericPrice = 1,
    /// <summary>
    /// Страница содержит признак цены по запросу.
    /// </summary>
    PriceOnRequest = 2
}
