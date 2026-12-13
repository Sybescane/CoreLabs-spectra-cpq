namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Представляет одну ссылку, возвращенную поисковым провайдером по запросу товара.
/// </summary>
public sealed record WebSearchLink
{
    /// <summary>
    /// Создает ссылку из поисковой выдачи.
    /// </summary>
    public WebSearchLink(string url, string domain, string title = "")
    {
        Url = url;
        Domain = domain;
        Title = title;
    }

    /// <summary>
    /// Абсолютный URL страницы из поисковой выдачи.
    /// </summary>
    public string Url { get; init; }

    /// <summary>
    /// Домен, полученный от поискового провайдера или извлеченный из URL.
    /// </summary>
    public string Domain { get; init; }

    /// <summary>
    /// Заголовок результата поиска.
    /// </summary>
    public string Title { get; init; }
}
