using Core.CPQ.Company.Domain.Repositories;
using Core.CPQ.Company.Infrastructure.Persistence;
using Core.CPQ.Company.Infrastructure.Persistence.Repositories;
using Core.CPQ.Framework.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Company.Infrastructure;

public static class CompanyInfrastructureServiceExtension
{
    public static IServiceCollection AddCompanyInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string? legacyConnectionString = null)
    {
        services.AddDbContext<CompanyDbContext>(options =>
        {
            options.UseNpgsql(connectionString,
                b => b.MigrationsAssembly(typeof(CompanyDbContext).Assembly.FullName));
        });

        services.AddDbMigrator<CompanyDbContext>();
        services.AddScoped<ICompanyUnitOfWork, CompanyUnitOfWork>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();

        if (!string.IsNullOrWhiteSpace(legacyConnectionString))
        {
            services.AddDbContext<LegacyCompanyDbContext>(options =>
            {
                options.UseNpgsql(legacyConnectionString);
            });
            services.AddScoped<CompanyDataMigrator>();
        }

        return services;
    }

    public static async Task UseCompanyInfrastructureAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var migrator = scope.ServiceProvider.GetService<CompanyDataMigrator>();
        if (migrator is not null)
        {
            await migrator.MigrateAsync(cancellationToken);
        }
    }
}
