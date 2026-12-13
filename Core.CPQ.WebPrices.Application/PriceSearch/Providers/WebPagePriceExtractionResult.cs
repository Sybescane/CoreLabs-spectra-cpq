using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch.Providers;

/// <summary>
/// Результат попытки извлечь цену и availability со страницы источника.
/// </summary>
public sealed record WebPagePriceExtractionResult(
    string Name,
    decimal? Price,
    PriceExtractionMethod Method,
    WebPagePriceAvailability Availability = WebPagePriceAvailability.Unknown,
    string Currency = "RUB",
    string Unit = "");
