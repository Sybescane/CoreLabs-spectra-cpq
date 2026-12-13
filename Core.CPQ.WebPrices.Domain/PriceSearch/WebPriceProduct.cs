namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Представляет одну строку товара, прочитанную из загруженного Excel-файла перед запуском поиска цен.
/// </summary>
public sealed record WebPriceProduct
{
    /// <summary>
    /// Создает входные данные для поиска цены по строке товара.
    /// </summary>
    public WebPriceProduct(int rowNumber, string productId, string query)
    {
        RowNumber = rowNumber;
        ProductId = productId;
        Query = query;
    }

    /// <summary>
    /// Номер исходной строки в Excel. Используется для связи результата с исходным файлом.
    /// </summary>
    public int RowNumber { get; init; }

    /// <summary>
    /// Идентификатор товара из исходного файла или номер строки, если колонки с идентификатором нет.
    /// </summary>
    public string ProductId { get; init; }

    /// <summary>
    /// Поисковый запрос, собранный из названия товара и опционального поля типа.
    /// </summary>
    public string Query { get; init; }
}
