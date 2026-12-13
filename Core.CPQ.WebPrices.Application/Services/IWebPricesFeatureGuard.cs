using Core.CPQ.Framework.Context;

namespace Core.CPQ.WebPrices.Application.Services;

/// <summary>
/// Контракт компонента WebPrices.
/// </summary>
public interface IWebPricesFeatureGuard
{
    Task EnsureAvailableAsync(RequestContext context, CancellationToken ct = default);
}
