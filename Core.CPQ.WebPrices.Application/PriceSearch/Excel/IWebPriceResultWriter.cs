using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Компонент записи итогового Excel-файла WebPrices.
/// </summary>
public interface IWebPriceResultWriter
{
    Task WriteAsync(
        Stream source,
        Stream destination,
        IReadOnlyCollection<WebPriceItemResult> results,
        WebPriceExcelWriteOptions options,
        CancellationToken ct = default);
}
