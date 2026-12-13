using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class ProductTemplateFieldConfiguration : IEntityTypeConfiguration<ProductTemplateFieldEntity>
{
    public void Configure(EntityTypeBuilder<ProductTemplateFieldEntity> builder)
    {
        builder.ToTable("product_template_fields");

        builder.ConfigureFieldDefinition();

        builder.HasOne(x => x.ProductTemplate)
            .WithMany(x => x.Fields)
            .HasForeignKey(x => x.ProductTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.ProductTemplateId, x.Key })
            .IsUnique();

        builder.HasIndex(x => new { x.ProductTemplateId, x.Order });
    }
}
