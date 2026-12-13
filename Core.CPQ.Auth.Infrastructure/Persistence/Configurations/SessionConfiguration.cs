using Core.CPQ.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("auth_sessions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AccountId).IsRequired();
        builder.Property(x => x.ExternalIdentityId);
        builder.Property(x => x.MembershipId);
        builder.Property(x => x.Audience).IsRequired().HasConversion<int>();
        builder.Property(x => x.RefreshToken).IsRequired();
        builder.Property(x => x.DeviceName).HasMaxLength(200);
        builder.Property(x => x.UserAgent).HasMaxLength(500);
        builder.Property(x => x.IpAddress).HasMaxLength(64);
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.ExpiresAt).IsRequired();

        builder.HasIndex(x => x.RefreshToken).IsUnique();
        builder.HasIndex(x => x.AccountId);
        builder.HasIndex(x => x.ExternalIdentityId);
        builder.HasIndex(x => x.MembershipId);
        builder.HasIndex(x => new { x.AccountId, x.Audience });
    }
}
