namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Представляет одну цену, найденную на одной веб-странице по поисковому запросу товара.
/// </summary>
public sealed record WebPriceCandidate
{
    /// <summary>
    /// Исходный поисковый запрос, по которому была найдена цена.
    /// </summary>
    public required string Query { get; init; }

    /// <summary>
    /// Цена, приведенная к нормализованной единице измерения.
    /// </summary>
    public required decimal UnitPrice { get; init; }

    /// <summary>
    /// Код валюты нормализованной цены. Для текущего сценария по умолчанию используется RUB.
    /// </summary>
    public string Currency { get; init; } = "RUB";

    /// <summary>
    /// Нормализованная единица измерения цены.
    /// </summary>
    public string Unit { get; init; } = string.Empty;

    /// <summary>
    /// Цена в том виде, в котором она была найдена на странице.
    /// </summary>
    public decimal SourcePrice { get; init; }

    /// <summary>
    /// Код валюты цены, найденной на странице.
    /// </summary>
    public string SourceCurrency { get; init; } = "RUB";

    /// <summary>
    /// Единица измерения цены, найденной на странице.
    /// </summary>
    public string SourceUnit { get; init; } = string.Empty;

    /// <summary>
    /// Коэффициент, примененный к исходной цене для получения нормализованной цены.
    /// </summary>
    public decimal? ConversionFactor { get; init; }

    /// <summary>
    /// Человекочитаемое название источника, обычно название товара со страницы или заголовок поисковой выдачи.
    /// </summary>
    public string SourceName { get; init; } = string.Empty;

    /// <summary>
    /// Домен страницы-источника.
    /// </summary>
    public string SourceDomain { get; init; } = string.Empty;

    /// <summary>
    /// URL страницы, на которой была найдена цена.
    /// </summary>
    public required string SourceUrl { get; init; }

    /// <summary>
    /// Заголовок, который поисковый провайдер вернул для URL источника.
    /// </summary>
    public string SearchTitle { get; init; } = string.Empty;

    /// <summary>
    /// Название товара, извлеченное со страницы-источника, если оно доступно.
    /// </summary>
    public string ExtractedProductName { get; init; } = string.Empty;

    /// <summary>
    /// Способ парсинга, которым была получена эта цена.
    /// </summary>
    public PriceExtractionMethod ExtractionMethod { get; init; } = PriceExtractionMethod.Unknown;

    /// <summary>
    /// Приоритет источника цены. Чем больше значение, тем предпочтительнее кандидат.
    /// </summary>
    public int SourcePriority { get; init; }

    /// <summary>
    /// Причина назначения приоритета источника.
    /// </summary>
    public string SourcePriorityReason { get; init; } = string.Empty;

    /// <summary>
    /// Указывает, что цена была найдена на приоритетном источнике.
    /// </summary>
    public bool IsPreferredSource => SourcePriority > 0;
}
