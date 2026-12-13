namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Определяет приоритет источника найденной цены.
/// </summary>
public interface IWebPriceSourcePriorityResolver
{
    WebPriceSourcePriority Resolve(string sourceDomain, string sourceUrl);
}
