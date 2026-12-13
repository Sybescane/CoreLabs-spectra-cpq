using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class FieldValueConfiguration : IEntityTypeConfiguration<FieldValueEntity>
{
    public void Configure(EntityTypeBuilder<FieldValueEntity> builder)
    {
        builder.ToTable("field_values");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FieldId)
            .IsRequired();

        builder.Property(x => x.FormId)
            .IsRequired(false);

        builder.Property(x => x.OwnerType)
            .IsRequired();

        builder.Property(x => x.ValueJson)
            .HasColumnType("jsonb");

        // ===== индексы =====

        builder.HasIndex(x => x.CompanyId);

        builder.HasIndex(x => new { x.CompanyId, x.OwnerType, x.OwnerId });

        builder.HasIndex(x => new { x.OwnerType, x.OwnerId, x.FieldId })
            .IsUnique();

        builder.HasIndex(x => new { x.FieldId, x.ValueString });
        builder.HasIndex(x => new { x.FieldId, x.ValueNumber });
        builder.HasIndex(x => new { x.FieldId, x.ValueDateTime });
    }}
