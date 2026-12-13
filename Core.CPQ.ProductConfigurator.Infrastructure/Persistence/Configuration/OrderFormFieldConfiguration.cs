using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class OrderFormFieldConfiguration : IEntityTypeConfiguration<OrderFormFieldEntity>
{
    public void Configure(EntityTypeBuilder<OrderFormFieldEntity> builder)
    {
        builder.ToTable("order_form_fields");

        builder.ConfigureFieldDefinition();

        builder.HasOne(x => x.Form)
            .WithMany(x => x.Fields)
            .HasForeignKey(x => x.FormId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.FormId, x.Key })
            .IsUnique();

        builder.HasIndex(x => new { x.FormId, x.Order });
    }
}
