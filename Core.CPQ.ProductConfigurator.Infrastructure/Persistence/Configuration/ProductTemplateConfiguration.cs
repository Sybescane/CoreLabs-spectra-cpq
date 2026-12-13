using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class ProductTemplateConfiguration : IEntityTypeConfiguration<ProductTemplateEntity>
{
    public void Configure(EntityTypeBuilder<ProductTemplateEntity> builder)
    {
        builder.ToTable("product_templates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.CategoryId)
            .IsRequired();

        builder.Property(x => x.Version)
            .IsRequired();

        builder.HasIndex(x => x.CompanyId);

        builder.HasIndex(x => new { x.CompanyId, x.Name })
            .IsUnique();
        
        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.OwnsOne(x => x.Pricing, pricing =>
        {
            pricing.Property(p => p.BasePrice)
                .HasColumnName("base_price");

            pricing.Property(p => p.UnitPriceFormula)
                .HasColumnName("unit_price_formula");

            pricing.Property(p => p.PricingMode)
                .HasColumnName("pricing_mode")
                .IsRequired();

            pricing.OwnsMany(p => p.UnitOptions, opt =>
            {
                opt.ToTable("product_template_unit_options");
                
                opt.HasKey(x => x.Id);
                
                opt.Property(x => x.Id)
                    .ValueGeneratedNever();

                opt.WithOwner()
                    .HasForeignKey("ProductTemplateId");

                opt.Property(o => o.UnitsPerPack)
                    .IsRequired();

                opt.Property(o => o.PackPrice)
                    .IsRequired();
            });
        });
    }
}
