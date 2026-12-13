using Core.CPQ.Support.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Support.Infrastructure.Repositories.Configuration;

internal class SupportRequestAttachmentConfiguration : IEntityTypeConfiguration<SupportRequestAttachmentEntity>
{
    public void Configure(EntityTypeBuilder<SupportRequestAttachmentEntity> builder)
    {
        builder.ToTable("support_request_attachments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SupportRequestId)
            .IsRequired();

        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(x => x.ObjectName)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(x => x.SupportRequestId);
        
        builder.HasOne(x => x.SupportRequest)
            .WithMany(x => x.Attachments)
            .HasForeignKey(x => x.SupportRequestId);
    }
}