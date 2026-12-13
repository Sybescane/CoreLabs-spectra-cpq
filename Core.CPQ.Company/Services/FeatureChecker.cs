using Core.CPQ.Company.Domain.Repositories;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Features;

namespace Core.CPQ.Company.Services;

internal sealed class FeatureChecker(
    ICompanyRepository companyRepository,
    ISystemFeatureCatalog featureCatalog,
    IFeatureStateCache featureStateCache)
    : IFeatureChecker
{
    public async Task<bool> HasFeatureAsync(
        Guid companyId,
        string featureId,
        CancellationToken ct = default)
    {
        var feature = GetRegisteredFeature(featureId);
        var enabledFeatureIds = await GetEnabledFeatureIdsAsync(companyId, ct);

        return enabledFeatureIds.Contains(feature.Id);
    }

    public async Task EnsureFeatureAsync(
        Guid companyId,
        string featureId,
        CancellationToken ct = default)
    {
        var feature = GetRegisteredFeature(featureId);
        var enabledFeatureIds = await GetEnabledFeatureIdsAsync(companyId, ct);

        if (!enabledFeatureIds.Contains(feature.Id))
            throw new ForbiddenAccessException(feature.Description);
    }

    private Task<IReadOnlySet<string>> GetEnabledFeatureIdsAsync(Guid companyId, CancellationToken ct)
    {
        return featureStateCache.GetOrAddAsync(
            companyId,
            async token =>
            {
                var company = await companyRepository.GetByIdAsync(companyId, token);
                return company?.SystemFeatures ?? [];
            },
            ct);
    }

    private SystemFeatureDefinition GetRegisteredFeature(string featureId)
    {
        return featureCatalog.GetById(featureId)
               ?? throw new InvalidOperationException(
                   $"System feature with id '{featureId}' is not registered in system feature catalog");
    }
}
