using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class OrderFormConfiguration : IEntityTypeConfiguration<OrderFormEntity>
{
    public void Configure(EntityTypeBuilder<OrderFormEntity> builder)
    {
        builder.ToTable("order_forms");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Order)
            .IsRequired();

        builder.HasOne(x => x.OrderTemplate)
            .WithMany(x => x.Forms)
            .HasForeignKey(x => x.OrderTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.OrderTemplateId, x.Order });
    }
}