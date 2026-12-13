using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Support.Api;

public static class SupportApiExtensions
{
    public static IMvcBuilder AddSupportControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(typeof(SupportApiAssemblyMarker).Assembly);
        return mvcBuilder;
    }
}
