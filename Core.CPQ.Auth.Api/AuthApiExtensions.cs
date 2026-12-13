using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Auth.Api;

public static class AuthApiExtensions
{
    public static IMvcBuilder AddAuthControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(typeof(AuthApiAssemblyMarker).Assembly);
        return mvcBuilder;
    }
}
