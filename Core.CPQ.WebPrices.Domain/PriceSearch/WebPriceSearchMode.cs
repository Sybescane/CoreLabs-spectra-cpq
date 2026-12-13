namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Описывает режим получения поисковой выдачи для задачи поиска цен.
/// </summary>
public enum WebPriceSearchMode
{
    /// <summary>
    /// Поисковый запрос сразу возвращает результат.
    /// </summary>
    Sync = 0,

    /// <summary>
    /// Поисковый запрос создает внешнюю операцию, результат которой забирается позже.
    /// </summary>
    Deferred = 1
}
