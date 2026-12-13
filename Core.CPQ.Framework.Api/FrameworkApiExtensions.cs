using Core.CPQ.Framework.Api.Authorization;
using Core.CPQ.Framework.Api.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Framework.Api;

public static class FrameworkApiExtensions
{
    public static IServiceCollection AddRequestContextFactory(this IServiceCollection services)
    {
        services.AddScoped<IRequestContextFactory, HttpRequestContextFactory>();
        return services;
    }

    public static IServiceCollection AddCustomerAuthorizationHandlers(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationPolicyProvider, CpqAuthorizationPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, CompanyAccessAuthorizationHandler>();
        services.AddScoped<IAuthorizationHandler, CompanyPermissionAuthorizationHandler>();
        services.AddScoped<IAuthorizationHandler, CompanyFeatureAuthorizationHandler>();
        return services;
    }

    public static IMvcBuilder AddFrameworkControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(typeof(FrameworkApiAssemblyMarker).Assembly);
        return mvcBuilder;
    }
}
