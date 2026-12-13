using Core.CPQ.Framework.Features;
using Microsoft.Extensions.Caching.Memory;

namespace Core.CPQ.Company.Services;

internal sealed class InMemoryFeatureStateCache(IMemoryCache cache) : IFeatureStateCache
{
    private static readonly TimeSpan SlidingExpiration = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan AbsoluteExpiration = TimeSpan.FromMinutes(30);

    public async Task<IReadOnlySet<string>> GetOrAddAsync(
        Guid companyId,
        Func<CancellationToken, Task<IEnumerable<string>>> factory,
        CancellationToken ct = default)
    {
        var key = BuildKey(companyId);
        if (cache.TryGetValue<IReadOnlySet<string>>(key, out var cachedFeatureIds) && cachedFeatureIds is not null)
            return cachedFeatureIds;

        var featureIds = (await factory(ct)).ToHashSet(StringComparer.Ordinal);

        cache.Set(
            key,
            featureIds,
            new MemoryCacheEntryOptions
            {
                SlidingExpiration = SlidingExpiration,
                AbsoluteExpirationRelativeToNow = AbsoluteExpiration
            });

        return featureIds;
    }

    public void Invalidate(Guid companyId)
    {
        cache.Remove(BuildKey(companyId));
    }

    private static string BuildKey(Guid companyId)
    {
        return $"system-features:{companyId:N}";
    }
}
