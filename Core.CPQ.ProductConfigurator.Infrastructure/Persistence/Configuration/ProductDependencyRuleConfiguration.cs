using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class ProductDependencyRuleConfiguration : IEntityTypeConfiguration<ProductDependencyRuleEntity>
{
    public void Configure(EntityTypeBuilder<ProductDependencyRuleEntity> builder)
    {
        builder.ToTable("product_dependency_rules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.QuantityFormula)
            .IsRequired();

        // ===== Source (основной шаблон) =====
        builder.HasOne(x => x.ProductTemplate)
            .WithMany(x => x.DependencyRules)
            .HasForeignKey(x => x.ProductTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        // ===== Target (зависимый шаблон) =====
        builder.HasOne(x => x.TargetProductTemplate)
            .WithMany(x => x.IncomingDependencyRules)
            .HasForeignKey(x => x.TargetProductTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        // ===== индексы =====

        builder.HasIndex(x => x.ProductTemplateId);
        builder.HasIndex(x => x.TargetProductTemplateId);

        builder.HasIndex(x => new { x.ProductTemplateId, x.TargetProductTemplateId });
    }
}