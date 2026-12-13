using Microsoft.AspNetCore.Http;

namespace Core.CPQ.WebPrices.Api.Endpoints;

/// <summary>
/// Multipart/form-data запрос на запуск WebPrices-задачи по загруженному Excel-файлу.
/// </summary>
public sealed class WebPriceJobSubmitRequest
{
    public IFormFile? File { get; init; }
    public int MaxLinks { get; init; } = 10;
    public string? Column { get; init; }
    public string? ProductColumn { get; init; }

    public string? GetProductColumn()
    {
        return string.IsNullOrWhiteSpace(ProductColumn) ? Column : ProductColumn;
    }
}
