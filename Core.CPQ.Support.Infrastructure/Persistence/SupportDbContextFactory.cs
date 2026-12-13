using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.CPQ.Support.Infrastructure.Persistence;

internal sealed class SupportDbContextFactory : IDesignTimeDbContextFactory<SupportDbContext>
{
    public SupportDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<SupportDbContext>()
            .UseNpgsql(
                "Host=localhost;Port=5432;Database=corecpq_support;Username=cpq;Password=cpqpassword",
                b => b.MigrationsAssembly(typeof(SupportDbContext).Assembly.FullName))
            .Options;

        return new SupportDbContext(options);
    }
}
