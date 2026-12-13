namespace Core.CPQ.Framework.Features;

public interface ISystemFeatureProvider
{
    IReadOnlyCollection<SystemFeatureDefinition> GetFeatures();
}
