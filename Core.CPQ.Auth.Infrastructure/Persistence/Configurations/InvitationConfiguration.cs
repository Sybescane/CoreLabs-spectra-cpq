using Core.CPQ.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Configurations;

public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
{
    public void Configure(EntityTypeBuilder<Invitation> builder)
    {
        builder.ToTable("invitations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Token)
            .IsRequired();

        builder.Property(x => x.RoleName)
            .HasMaxLength(200);

        builder.Property(x => x.DepartmentName)
            .HasMaxLength(200);

        builder.Property(x => x.InvitedAccountId);

        builder.HasIndex(x => x.Token)
            .IsUnique();

        builder.HasIndex(x => new { x.CompanyId, x.Email });
        builder.HasIndex(x => x.InvitedAccountId);

        builder.OwnsOne(x => x.AuditInfo);
    }
}
