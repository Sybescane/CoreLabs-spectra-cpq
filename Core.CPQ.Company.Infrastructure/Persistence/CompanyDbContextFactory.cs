using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.CPQ.Company.Infrastructure.Persistence;

internal sealed class CompanyDbContextFactory : IDesignTimeDbContextFactory<CompanyDbContext>
{
    public CompanyDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<CompanyDbContext>()
            .UseNpgsql(
                "Host=localhost;Port=5432;Database=corecpq_companies;Username=cpq;Password=cpqpassword",
                b => b.MigrationsAssembly(typeof(CompanyDbContext).Assembly.FullName))
            .Options;

        return new CompanyDbContext(options);
    }
}
