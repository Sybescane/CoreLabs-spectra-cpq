using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserRole = Core.CPQ.OrganizationAccess.Domain.Entities.Role;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Configuration;

public class RoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("roles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.Permissions)
            .HasColumnType("text[]");

        builder.HasIndex(x => x.Name)
            .IsUnique();

        builder.HasIndex(x => new { x.CompanyId, x.Name });
    }
}
