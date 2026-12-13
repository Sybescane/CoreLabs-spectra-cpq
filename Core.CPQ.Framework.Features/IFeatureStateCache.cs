namespace Core.CPQ.Framework.Features;

public interface IFeatureStateCache
{
    Task<IReadOnlySet<string>> GetOrAddAsync(
        Guid companyId,
        Func<CancellationToken, Task<IEnumerable<string>>> factory,
        CancellationToken ct = default);

    void Invalidate(Guid companyId);
}
