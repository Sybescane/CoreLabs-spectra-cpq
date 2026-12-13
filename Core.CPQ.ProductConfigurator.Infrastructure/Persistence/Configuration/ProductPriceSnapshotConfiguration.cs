using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class ProductPriceSnapshotConfiguration : IEntityTypeConfiguration<ProductPriceSnapshotEntity>
{
    public void Configure(EntityTypeBuilder<ProductPriceSnapshotEntity> builder)
    {
        builder.ToTable("product_price_snapshots");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderId)
            .IsRequired();

        builder.Property(x => x.VariantId)
            .IsRequired();

        builder.Property(x => x.ProductId)
            .IsRequired();

        builder.Property(x => x.ProductTemplateId)
            .IsRequired();

        builder.Property(x => x.ProductTemplateVersion)
            .IsRequired();

        builder.Property(x => x.Quantity)
            .IsRequired();

        builder.Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(x => x.PricingMode)
            .IsRequired();

        builder.Property(x => x.CalculatedSourceType)
            .IsRequired();

        builder.Property(x => x.SelectedSourceType)
            .IsRequired();

        builder.Property(x => x.FinalUnitPrice)
            .IsRequired();

        builder.Property(x => x.FinalTotalPrice)
            .IsRequired();

        builder.Property(x => x.SourceName)
            .HasMaxLength(300);

        builder.Property(x => x.SourceUrl)
            .HasMaxLength(2048);

        builder.Property(x => x.CalculationMessage)
            .HasMaxLength(1000);

        builder.Property(x => x.OverrideReason)
            .HasMaxLength(1000);

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.PricedAt)
            .IsRequired();

        builder.Property(x => x.PackagingJson)
            .HasColumnType("jsonb");

        builder.OwnsOne(x => x.AuditInfo);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.OrderId);
        builder.HasIndex(x => x.VariantId);
        builder.HasIndex(x => x.ProductId);
        builder.HasIndex(x => new { x.ProductId, x.Status });
        builder.HasIndex(x => new { x.CompanyId, x.ProductId, x.PricedAt });

        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
