using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Framework.Api.Errors;

public static class ErrorHandlingServiceCollectionExtensions
{
    public static IServiceCollection AddCoreErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<CoreExceptionHandler>();

        return services;
    }

    public static IApplicationBuilder UseCoreErrorHandling(this IApplicationBuilder app)
    {
        app.UseExceptionHandler();

        return app;
    }
}
