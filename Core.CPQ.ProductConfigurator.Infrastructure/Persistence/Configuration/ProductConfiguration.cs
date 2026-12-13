using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class ProductConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        builder.ToTable("products");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductTemplateId)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.OrderId);
        builder.HasIndex(x => x.VariantId);
        builder.HasIndex(x => new { x.OrderId, x.VariantId });

        builder.OwnsOne(x => x.AuditInfo);
        
        builder.HasOne(x => x.Order)
            .WithMany()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(x => x.Variant)
            .WithMany(v => v.Products)
            .HasForeignKey(x => x.VariantId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(x => x.ProductTemplate)
            .WithMany(t => t.Products)
            .HasForeignKey(x => x.ProductTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

