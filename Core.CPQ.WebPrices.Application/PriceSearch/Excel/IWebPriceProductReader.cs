using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Компонент чтения входного Excel-файла WebPrices.
/// </summary>
public interface IWebPriceProductReader
{
    Task<IReadOnlyCollection<WebPriceProduct>> ReadAsync(
        Stream source,
        WebPriceExcelReadOptions options,
        CancellationToken ct = default);
}
