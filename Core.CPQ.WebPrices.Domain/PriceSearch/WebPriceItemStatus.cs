namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Описывает состояние обработки одной строки товара из загруженного Excel-файла.
/// </summary>
public enum WebPriceItemStatus
{
    /// <summary>
    /// Строка товара еще не была обработана.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Для строки товара сейчас выполняется поиск и разбор страниц.
    /// </summary>
    Processing = 1,

    /// <summary>
    /// Для строки товара найден хотя бы один вариант цены.
    /// </summary>
    Found = 2,

    /// <summary>
    /// Поиск завершился, но не вернул ссылок по запросу товара.
    /// </summary>
    NoLinks = 3,

    /// <summary>
    /// Поиск вернул ссылки, но цену не удалось извлечь ни с одной страницы.
    /// </summary>
    NoPriceFound = 4,

    /// <summary>
    /// Поисковый провайдер завершился ошибкой до обработки ссылок.
    /// </summary>
    SearchFailed = 5,

    /// <summary>
    /// Обработка строки товара была отменена.
    /// </summary>
    Cancelled = 6,

    /// <summary>
    /// Для строки товара создан отложенный поисковый запрос, система ожидает результат выдачи.
    /// </summary>
    WaitingSearchResult = 7
}
