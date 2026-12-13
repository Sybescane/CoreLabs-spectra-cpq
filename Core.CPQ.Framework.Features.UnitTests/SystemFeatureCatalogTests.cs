using Core.CPQ.Framework.Features;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Framework.Features.UnitTests;

public sealed class SystemFeatureCatalogTests
{
    [Fact]
    public void GetAll_ReturnsFeaturesFromAllRegisteredProviders()
    {
        var services = new ServiceCollection()
            .AddSystemFeatureProvider<FirstFeatureProvider>()
            .AddSystemFeatureProvider<SecondFeatureProvider>();

        var catalog = services.BuildServiceProvider().GetRequiredService<ISystemFeatureCatalog>();

        var featureIds = catalog.GetAll().Select(x => x.Id).ToArray();

        Assert.Contains("first_feature", featureIds);
        Assert.Contains("second_feature", featureIds);
    }

    [Fact]
    public void GetAll_ThrowsWhenFeatureIdDuplicated()
    {
        var services = new ServiceCollection()
            .AddSystemFeatureProvider<DuplicateFeatureProviderA>()
            .AddSystemFeatureProvider<DuplicateFeatureProviderB>();

        var catalog = services.BuildServiceProvider().GetRequiredService<ISystemFeatureCatalog>();

        var exception = Assert.Throws<InvalidOperationException>(() => catalog.GetAll());
        Assert.Contains("duplicate_feature", exception.Message);
    }

    private sealed class FirstFeatureProvider : ISystemFeatureProvider
    {
        public IReadOnlyCollection<SystemFeatureDefinition> GetFeatures()
        {
            return [new("first_feature", "Tests", "First", "First feature")];
        }
    }

    private sealed class SecondFeatureProvider : ISystemFeatureProvider
    {
        public IReadOnlyCollection<SystemFeatureDefinition> GetFeatures()
        {
            return [new("second_feature", "Tests", "Second", "Second feature")];
        }
    }

    private sealed class DuplicateFeatureProviderA : ISystemFeatureProvider
    {
        public IReadOnlyCollection<SystemFeatureDefinition> GetFeatures()
        {
            return [new("duplicate_feature", "Tests", "Duplicate A", "Duplicate feature")];
        }
    }

    private sealed class DuplicateFeatureProviderB : ISystemFeatureProvider
    {
        public IReadOnlyCollection<SystemFeatureDefinition> GetFeatures()
        {
            return [new("duplicate_feature", "Tests", "Duplicate B", "Duplicate feature")];
        }
    }
}
