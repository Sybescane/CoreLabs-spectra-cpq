using Core.CPQ.Auth.Contract.Config;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Auth.Initializers;
using Core.CPQ.Auth.Services;
using Core.CPQ.Auth.Services.Accounts;
using Core.CPQ.Auth.Services.PasswordReset;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Auth;

public static class AuthServiceExtension
{
    public static IServiceCollection AddAuthService(this IServiceCollection services, IConfiguration configuration)
    {
        var adminIdentityConfig = configuration.GetSection("AdminMembership").Get<AdminIdentityConfig>()
                                  ?? throw new InvalidOperationException(
                                      "AdminMembership identity configuration is not configured properly.");

        services.AddSingleton(adminIdentityConfig);
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IAccountProvisioningService>(sp =>
            (IAccountProvisioningService)sp.GetRequiredService<IAccountService>());
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IInvitationService, InvitationService>();
        services.AddScoped<IInvitationEmailBuilder, InvitationEmailBuilder>();
        services.AddScoped<IPasswordResetService, PasswordResetService>();
        services.AddScoped<IPasswordResetEmailBuilder, PasswordResetEmailBuilder>();
        services.AddScoped<AdminIdentityInitializer>();
        services.AddScoped(typeof(IPasswordHasher<>), typeof(PasswordHasher<>));
        services.Configure<PasswordHasherOptions>(opt =>
        {
            opt.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3;
            opt.IterationCount = 10_000;
        });

        return services;
    }

    public static async ValueTask UseAuthService(this IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var adminInitializer = scope.ServiceProvider.GetRequiredService<AdminIdentityInitializer>();
        await adminInitializer.Initialize();
    }
}
