using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.Api;

public static class ProductConfiguratorApiExtensions
{
    public static IMvcBuilder AddProductConfiguratorControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(typeof(ProductConfiguratorApiAssemblyMarker).Assembly);
        return mvcBuilder;
    }
}
