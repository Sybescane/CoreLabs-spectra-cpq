using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence;

internal sealed class OrganizationAccessDbContextFactory : IDesignTimeDbContextFactory<OrganizationAccessDbContext>
{
    public OrganizationAccessDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<OrganizationAccessDbContext>()
            .UseNpgsql(
                "Host=localhost;Port=5432;Database=corecpq_users;Username=cpq;Password=cpqpassword",
                b => b.MigrationsAssembly(typeof(OrganizationAccessDbContext).Assembly.FullName))
            .Options;

        return new OrganizationAccessDbContext(options);
    }
}
