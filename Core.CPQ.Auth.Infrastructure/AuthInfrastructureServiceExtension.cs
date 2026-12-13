using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Auth.Infrastructure.Persistence;
using Core.CPQ.Auth.Infrastructure.Persistence.Repositories;
using Core.CPQ.Auth.Infrastructure.Tokens;
using Core.CPQ.Framework.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Auth.Infrastructure;

public static class AuthInfrastructureServiceExtension
{
    public static IServiceCollection AddAuthInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AuthDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(typeof(AuthDbContext).Assembly.FullName));
        });

        services.AddScoped<IAuthUnitOfWork, AuthUnitOfWork>();
        services.AddDbMigrator<AuthDbContext>();
        services.AddScoped<ITokenManager, TokenManager>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IExternalIdentityRepository, ExternalIdentityRepository>();
        services.AddScoped<IInvitationRepository, InvitationRepository>();
        services.AddScoped<IPasswordResetAttemptRepository, PasswordResetAttemptRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();

        return services;
    }
}
