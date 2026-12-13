namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Представляет итог обработки одной строки товара из загруженного Excel-файла.
/// </summary>
public sealed record WebPriceItemResult
{
    /// <summary>
    /// Номер исходной строки в Excel.
    /// </summary>
    public required int RowNumber { get; init; }

    /// <summary>
    /// Идентификатор товара из исходного файла или номер строки, если отдельного идентификатора нет.
    /// </summary>
    public required string ProductId { get; init; }

    /// <summary>
    /// Поисковый запрос, использованный для строки товара.
    /// </summary>
    public required string Query { get; init; }

    /// <summary>
    /// Статус обработки строки товара.
    /// </summary>
    public required WebPriceItemStatus Status { get; init; }

    /// <summary>
    /// Все найденные варианты цен для строки товара.
    /// </summary>
    public IReadOnlyCollection<WebPriceCandidate> Candidates { get; init; } = [];

    /// <summary>
    /// Сообщение об ошибке, сохраненное для неуспешно обработанной строки.
    /// </summary>
    public string Error { get; init; } = string.Empty;

    /// <summary>
    /// Указывает, что строка успешно обработана с найденной ценой.
    /// </summary>
    public bool IsSuccessful => Status is WebPriceItemStatus.Found;

    /// <summary>
    /// Указывает, что строка завершена без найденной цены.
    /// </summary>
    public bool IsFailed => !IsSuccessful;

    /// <summary>
    /// Указывает, завершилась ли строка критической ошибкой обработки.
    /// </summary>
    public bool HasErrors => Status is WebPriceItemStatus.SearchFailed;
}
