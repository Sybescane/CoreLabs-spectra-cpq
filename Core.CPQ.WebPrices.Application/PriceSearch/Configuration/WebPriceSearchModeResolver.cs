using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Компонент выбора правила или стратегии WebPrices.
/// </summary>
internal sealed class WebPriceSearchModeResolver(IOptions<WebPriceSearchProcessingOptions> options)
    : IWebPriceSearchModeResolver
{
    /// <summary>
    /// Определяет подходящее правило, режим или стратегию WebPrices.
    /// </summary>
    public WebPriceSearchMode Resolve()
    {
        return options.Value.SearchMode;
    }
}
