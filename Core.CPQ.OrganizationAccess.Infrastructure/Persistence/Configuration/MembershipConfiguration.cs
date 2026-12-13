using Core.CPQ.OrganizationAccess.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Configuration;

public sealed class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.ToTable("memberships");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AccountId).IsRequired();
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.RoleId).IsRequired();
        builder.Property(x => x.DepartmentId).IsRequired();
        builder.Property(x => x.Position).HasMaxLength(100);
        builder.Property(x => x.Status).IsRequired().HasConversion<int>();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.AccountId);
        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => new { x.AccountId, x.CompanyId }).IsUnique();
        builder.HasIndex(x => new { x.CompanyId, x.DepartmentId });
        builder.HasIndex(x => new { x.CompanyId, x.RoleId });

        builder.HasOne(x => x.Role)
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Department)
            .WithMany()
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
