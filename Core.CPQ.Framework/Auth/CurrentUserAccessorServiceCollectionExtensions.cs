using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Auth.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Framework.Auth;

public static class CurrentUserAccessorServiceCollectionExtensions
{
    public static IServiceCollection AddCurrentUserAccessor(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserAccessor, HttpContextUserAccessor>();
        return services;
    }
}
