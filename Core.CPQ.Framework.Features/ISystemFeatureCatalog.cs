namespace Core.CPQ.Framework.Features;

public interface ISystemFeatureCatalog
{
    IReadOnlyCollection<SystemFeatureDefinition> GetAll();

    SystemFeatureDefinition? GetById(string featureId);

    bool Exists(string featureId);
}
