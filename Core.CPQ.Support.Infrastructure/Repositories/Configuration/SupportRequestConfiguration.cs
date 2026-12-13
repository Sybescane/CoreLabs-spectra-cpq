using Core.CPQ.Support.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Support.Infrastructure.Repositories.Configuration;

internal class SupportRequestConfiguration : IEntityTypeConfiguration<SupportRequestEntity>
{
    public void Configure(EntityTypeBuilder<SupportRequestEntity> builder)
    {
        builder.ToTable("support_requests");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MembershipId)
            .IsRequired();

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.Comment)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.IsContactAllowed)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        // Индексы
        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.MembershipId);
        builder.HasIndex(x => x.CreatedAt);

        // Связь с вложениями
        builder.HasMany(x => x.Attachments)
            .WithOne(x => x.SupportRequest)
            .HasForeignKey(x => x.SupportRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}