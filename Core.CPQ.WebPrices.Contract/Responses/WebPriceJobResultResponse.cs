namespace Core.CPQ.WebPrices.Contract.Responses;

/// <summary>
/// DTO ответа WebPrices API.
/// </summary>
public sealed record WebPriceJobResultResponse
{
    /// <summary>
    /// Загружаемый Excel-файл с товарами.
    /// </summary>
    public required Stream File { get; init; }

    /// <summary>
    /// Имя файла для скачивания или сохранения.
    /// </summary>
    public required string FileName { get; init; }

    /// <summary>
    /// MIME type файла.
    /// </summary>
    public required string ContentType { get; init; }
}
