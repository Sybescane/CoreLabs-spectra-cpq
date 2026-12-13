using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Core.CPQ.Framework.Features;

public static class FeaturesServiceCollectionExtensions
{
    public static IServiceCollection AddSystemFeatures(this IServiceCollection services)
    {
        services.TryAddSingleton<ISystemFeatureCatalog, SystemFeatureCatalog>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<ISystemFeatureProvider, CoreSystemFeatureProvider>());
        return services;
    }

    public static IServiceCollection AddSystemFeatureProvider<TProvider>(this IServiceCollection services)
        where TProvider : class, ISystemFeatureProvider
    {
        services.AddSystemFeatures();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<ISystemFeatureProvider, TProvider>());
        return services;
    }
}
