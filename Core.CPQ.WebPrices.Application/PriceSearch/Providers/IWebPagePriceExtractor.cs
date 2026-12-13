namespace Core.CPQ.WebPrices.Application.PriceSearch.Providers;

/// <summary>
/// Компонент извлечения цены со страницы источника.
/// </summary>
public interface IWebPagePriceExtractor
{
    Task<WebPagePriceExtractionResult> ExtractAsync(
        string url,
        CancellationToken ct = default);
}
