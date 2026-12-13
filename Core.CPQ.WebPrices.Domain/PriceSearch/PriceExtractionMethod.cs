namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Описывает способ, которым цена была извлечена со страницы.
/// </summary>
public enum PriceExtractionMethod
{
    /// <summary>
    /// Способ извлечения неизвестен или цена не была найдена.
    /// </summary>
    Unknown = 0,

    /// <summary>
    /// Цена извлечена из JSON-LD метаданных товара.
    /// </summary>
    JsonLd = 1,

    /// <summary>
    /// Цена извлечена из элемента с атрибутом itemprop="price".
    /// </summary>
    ItemProp = 2,

    /// <summary>
    /// Цена извлечена из meta-тегов с ценой товара.
    /// </summary>
    Meta = 3,

    /// <summary>
    /// Цена извлечена из текста страницы по шаблону с валютой.
    /// </summary>
    TextPattern = 4
}
