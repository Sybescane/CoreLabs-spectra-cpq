using Core.CPQ.OrganizationAccess.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Configuration;

public class OrgUnitConfiguration : IEntityTypeConfiguration<OrgUnit>
{
    public void Configure(EntityTypeBuilder<OrgUnit> builder)
    {
        builder.ToTable("org_units");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.ParentId);
        builder.HasIndex(x => new { x.CompanyId, x.ParentId });
    }
}
