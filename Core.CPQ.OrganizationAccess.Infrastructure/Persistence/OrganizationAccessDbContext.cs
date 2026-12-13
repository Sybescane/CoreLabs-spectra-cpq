using Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence;

public class OrganizationAccessDbContext(DbContextOptions<OrganizationAccessDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new RoleConfiguration());
        builder.ApplyConfiguration(new OrgUnitConfiguration());
        builder.ApplyConfiguration(new MembershipConfiguration());

        base.OnModelCreating(builder);
    }
}
