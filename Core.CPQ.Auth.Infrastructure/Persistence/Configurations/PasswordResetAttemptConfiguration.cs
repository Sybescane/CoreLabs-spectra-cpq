using Core.CPQ.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Configurations;

public class PasswordResetAttemptConfiguration : IEntityTypeConfiguration<PasswordResetAttempt>
{
    public void Configure(EntityTypeBuilder<PasswordResetAttempt> builder)
    {
        builder.ToTable("password_reset_attempts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AccountId)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Token)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.ExpiresAt)
            .IsRequired();

        builder.Property(x => x.IsUsed)
            .IsRequired();

        builder.HasIndex(x => x.Token)
            .IsUnique();

        builder.HasIndex(x => x.AccountId);
    }
}
