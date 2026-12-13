using Microsoft.Extensions.Configuration;

namespace Core.CPQ.Framework.Api.Cors;

public static class CoreCorsServiceCollectionExtensions
{
    public const string DefaultPolicyName = "ConfiguredFrontendApp";
    public const string DefaultSectionName = "Cors";

    public static IServiceCollection AddCoreCors(
        this IServiceCollection services,
        IConfiguration configuration,
        string policyName = DefaultPolicyName,
        string sectionName = DefaultSectionName)
    {
        var corsOptions = configuration.GetSection(sectionName).Get<CoreCorsOptions>()
                          ?? throw new InvalidOperationException(
                              $"{sectionName} configuration is not configured properly.");

        var allowedOrigins = corsOptions.AllowedOrigins
            .Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Select(origin => origin.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (allowedOrigins.Length == 0)
        {
            throw new InvalidOperationException(
                $"{sectionName}:AllowedOrigins must contain at least one origin.");
        }

        services.AddCors(options =>
        {
            options.AddPolicy(policyName, policy =>
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        return services;
    }
}
