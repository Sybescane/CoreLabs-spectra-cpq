namespace Core.CPQ.Framework.Features;

public interface IFeatureChecker
{
    Task<bool> HasFeatureAsync(
        Guid companyId,
        string featureId,
        CancellationToken ct = default);

    Task EnsureFeatureAsync(
        Guid companyId,
        string featureId,
        CancellationToken ct = default);
}
