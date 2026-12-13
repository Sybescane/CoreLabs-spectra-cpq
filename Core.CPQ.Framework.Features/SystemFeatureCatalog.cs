namespace Core.CPQ.Framework.Features;

internal sealed class SystemFeatureCatalog : ISystemFeatureCatalog
{
    private readonly Lazy<IReadOnlyDictionary<string, SystemFeatureDefinition>> _featuresById;

    public SystemFeatureCatalog(IEnumerable<ISystemFeatureProvider> providers)
    {
        _featuresById = new Lazy<IReadOnlyDictionary<string, SystemFeatureDefinition>>(
            () => BuildFeatureMap(providers),
            LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public IReadOnlyCollection<SystemFeatureDefinition> GetAll()
    {
        return _featuresById.Value.Values
            .OrderBy(x => x.Module, StringComparer.Ordinal)
            .ThenBy(x => x.Name, StringComparer.Ordinal)
            .ToArray();
    }

    public SystemFeatureDefinition? GetById(string featureId)
    {
        if (string.IsNullOrWhiteSpace(featureId))
            return null;

        return _featuresById.Value.GetValueOrDefault(featureId.Trim());
    }

    public bool Exists(string featureId)
    {
        return GetById(featureId) is not null;
    }

    private static IReadOnlyDictionary<string, SystemFeatureDefinition> BuildFeatureMap(
        IEnumerable<ISystemFeatureProvider> providers)
    {
        var features = providers
            .SelectMany(x => x.GetFeatures())
            .ToArray();

        var duplicates = features
            .GroupBy(x => x.Id, StringComparer.Ordinal)
            .Where(x => x.Count() > 1)
            .Select(x => x.Key)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();

        if (duplicates.Length > 0)
            throw new InvalidOperationException(
                $"Duplicate system feature ids registered: {string.Join(", ", duplicates)}");

        return features.ToDictionary(x => x.Id, StringComparer.Ordinal);
    }
}
