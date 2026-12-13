using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class OrderConfiguration : IEntityTypeConfiguration<OrderEntity>
{
    public void Configure(EntityTypeBuilder<OrderEntity> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TemplateId)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.TemplateId);
        builder.HasIndex(x => new { x.CompanyId, x.Number })
            .IsUnique();
        
        builder.OwnsOne(x => x.AuditInfo);

        // ===== Status =====
        builder.HasOne(x => x.CurrentStatus)
            .WithMany(s => s.Orders)
            .HasForeignKey(x => x.CurrentStatusId)
            .OnDelete(DeleteBehavior.Restrict);
        
        // ===== Сomments =====
        builder.HasMany(x => x.Comments)
            .WithOne(x => x.Order)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(x => x.Variants)
            .WithOne(v => v.Order)
            .HasForeignKey(v => v.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
