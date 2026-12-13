using Core.CPQ.Company.API.Host.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Core.CPQ.Company.API.Host.Context;

public static class PlatformAdminContextServiceCollectionExtensions
{
    public static IServiceCollection AddPlatformAdminContext(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentPlatformAdminAccessor, HttpContextPlatformAdminAccessor>();
        services.AddScoped<IPlatformAdminContextFactory, PlatformAdminContextFactory>();
        services.AddScoped<IAuthorizationHandler, PlatformAdminAuthorizationHandler>();

        return services;
    }
}
