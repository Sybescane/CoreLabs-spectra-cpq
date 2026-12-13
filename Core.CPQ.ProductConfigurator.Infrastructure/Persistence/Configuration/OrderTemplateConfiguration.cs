using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class OrderTemplateConfiguration : IEntityTypeConfiguration<OrderTemplateEntity>
{
    public void Configure(EntityTypeBuilder<OrderTemplateEntity> builder)
    {
        builder.ToTable("order_templates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.Version)
            .IsRequired();

        builder.Property(x => x.IsDefault)
            .IsRequired();

        builder.HasIndex(x => x.CompanyId);

        builder.HasIndex(x => new { x.CompanyId, x.Name })
            .IsUnique();
        
        builder.HasMany(x => x.Statuses)
            .WithOne(x => x.OrderTemplate)
            .HasForeignKey(x => x.OrderTemplateId);
        
        builder.OwnsOne(x => x.AuditInfo);
    }
}