using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Features;
using Core.CPQ.WebPrices.Contract;

namespace Core.CPQ.WebPrices.Application.Services;

/// <summary>
/// Проверяет доступность feature WebPrices для компании перед выполнением операции.
/// </summary>
internal sealed class WebPricesFeatureGuard(
    IFeatureChecker featureChecker)
    : IWebPricesFeatureGuard
{
    /// <summary>
    /// Выполняет операцию Ensure Available.
    /// </summary>
    public async Task EnsureAvailableAsync(RequestContext context, CancellationToken ct = default)
    {
        await featureChecker.EnsureFeatureAsync(context.CompanyId, WebPricesFeatureIds.WebPriceSearch, ct);
    }
}
