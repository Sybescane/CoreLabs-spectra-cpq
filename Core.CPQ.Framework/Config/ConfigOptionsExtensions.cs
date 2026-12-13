using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Core.CPQ.Framework.Config;

public static class ConfigOptionsExtensions
{
    public static IServiceCollection AddConfigOptions(this IServiceCollection services)
    {
        services
            .AddOptions<AppSettingsConfig>()
            .BindConfiguration("AppSettings")
            .ValidateOnStart();

        services.AddSingleton<
            IValidateOptions<AppSettingsConfig>,
            AppSettingsValidator>();
        
        return services;
    }
}