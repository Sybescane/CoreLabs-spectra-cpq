using Core.CPQ.Framework.EfCore;
using Core.CPQ.OrganizationAccess.Infrastructure.Persistence;
using Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Application.Persistence;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.OrganizationAccess.Infrastructure;

public static class OrganizationAccessInfrastructureServiceExtensions
{
    public static IServiceCollection AddOrganizationAccessInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<OrganizationAccessDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(typeof(OrganizationAccessDbContext).Assembly.FullName));
        });

        services.AddScoped<IOrganizationAccessUnitOfWork, OrganizationAccessUnitOfWork>();
        services.AddDbMigrator<OrganizationAccessDbContext>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IMembershipRepository, MembershipRepository>();
        services.AddScoped<IOrgUnitRepository, OrgUnitRepository>();

        return services;
    }
}
