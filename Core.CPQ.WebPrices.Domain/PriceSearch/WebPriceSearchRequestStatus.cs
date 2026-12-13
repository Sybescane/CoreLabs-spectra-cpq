namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Описывает состояние внешнего отложенного поискового запроса.
/// </summary>
public enum WebPriceSearchRequestStatus
{
    /// <summary>
    /// Локальная запись создана, внешний запрос еще не отправлен.
    /// </summary>
    Created = 0,

    /// <summary>
    /// Внешняя операция создана, система ожидает готовности результата.
    /// </summary>
    Waiting = 1,

    /// <summary>
    /// Внешняя операция завершена, поисковые ссылки сохранены локально.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Внешний поисковый запрос завершился ошибкой.
    /// </summary>
    Failed = 3,

    /// <summary>
    /// Запрос отменен вместе с задачей обработки.
    /// </summary>
    Cancelled = 4
}
