using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class OrderVariantConfiguration : IEntityTypeConfiguration<OrderVariantEntity>
{
    public void Configure(EntityTypeBuilder<OrderVariantEntity> builder)
    {
        builder.ToTable("order_variants");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.OrderId);

        builder.HasOne(x => x.Order)
            .WithMany(x => x.Variants)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}