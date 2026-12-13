using Core.CPQ.Documents.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Documents.Infrastructure.Persistence.Configurations;

internal sealed class DocumentTemplateConfiguration : IEntityTypeConfiguration<DocumentTemplateEntity>
{
    public void Configure(EntityTypeBuilder<DocumentTemplateEntity> builder)
    {
        builder.ToTable("document_templates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.IsArchived)
            .IsRequired();

        builder.OwnsOne(x => x.AuditInfo);

        builder.HasMany(x => x.Versions)
            .WithOne(x => x.DocumentTemplate)
            .HasForeignKey(x => x.DocumentTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => new { x.CompanyId, x.Name });
        builder.HasIndex(x => x.DraftVersionId)
            .IsUnique()
            .HasFilter("\"DraftVersionId\" IS NOT NULL");
        builder.HasIndex(x => x.PublishedVersionId)
            .IsUnique()
            .HasFilter("\"PublishedVersionId\" IS NOT NULL");
    }
}
