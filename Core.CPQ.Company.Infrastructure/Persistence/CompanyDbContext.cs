using Core.CPQ.Company.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Company.Infrastructure.Persistence;

public class CompanyDbContext(DbContextOptions<CompanyDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new CompanyConfiguration());

        base.OnModelCreating(builder);
    }
}
