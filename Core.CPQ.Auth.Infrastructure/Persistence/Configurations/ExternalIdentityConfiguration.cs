using Core.CPQ.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Configurations;

public sealed class ExternalIdentityConfiguration : IEntityTypeConfiguration<ExternalIdentity>
{
    public void Configure(EntityTypeBuilder<ExternalIdentity> builder)
    {
        builder.ToTable("external_identities");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AccountId).IsRequired();
        builder.Property(x => x.ProviderType).IsRequired().HasConversion<int>();
        builder.Property(x => x.ProviderUserId).IsRequired().HasMaxLength(254);
        builder.Property(x => x.PasswordHash);
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.LastLogin);

        builder.HasIndex(x => x.AccountId);
        builder.HasIndex(x => new { x.ProviderType, x.ProviderUserId }).IsUnique();

        builder.HasOne(x => x.Account)
            .WithMany(x => x.ExternalIdentities)
            .HasForeignKey(x => x.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
