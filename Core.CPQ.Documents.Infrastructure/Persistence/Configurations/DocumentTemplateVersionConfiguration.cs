using Core.CPQ.Documents.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Documents.Infrastructure.Persistence.Configurations;

internal sealed class DocumentTemplateVersionConfiguration : IEntityTypeConfiguration<DocumentTemplateVersionEntity>
{
    public void Configure(EntityTypeBuilder<DocumentTemplateVersionEntity> builder)
    {
        builder.ToTable("document_template_versions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.DocumentTemplateId)
            .IsRequired();

        builder.Property(x => x.Number)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.HtmlContent)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.CreatedBy)
            .IsRequired();

        builder.Property(x => x.ConcurrencyToken)
            .IsRequired();

        builder.Property(x => x.ReferencedVariablesJson)
            .HasColumnName("ReferencedVariables")
            .HasColumnType("jsonb");

        builder.HasOne(x => x.DocumentTemplate)
            .WithMany(x => x.Versions)
            .HasForeignKey(x => x.DocumentTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.DocumentTemplateId);
        builder.HasIndex(x => new { x.DocumentTemplateId, x.Number })
            .IsUnique();
        builder.HasIndex(x => new { x.DocumentTemplateId, x.Status })
            .IsUnique()
            .HasFilter("\"Status\" = 'Draft'");
    }
}
