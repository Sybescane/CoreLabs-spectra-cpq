using Core.CPQ.Company.Domain.Entities;
using Core.CPQ.Company.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Company.Infrastructure.Persistence;

internal sealed class LegacyCompanyDbContext(DbContextOptions<LegacyCompanyDbContext> options) : DbContext(options)
{
    public DbSet<Company.Domain.Entities.Company> Companies => Set<Company.Domain.Entities.Company>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new CompanyConfiguration());

        base.OnModelCreating(builder);
    }
}
