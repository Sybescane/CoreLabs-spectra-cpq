using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class OrderStatusConfiguration : IEntityTypeConfiguration<OrderStatusEntity>
{
    public void Configure(EntityTypeBuilder<OrderStatusEntity> builder)
    {
        builder.ToTable("order_statuses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderTemplateId)
            .IsRequired();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Color)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasOne(x => x.OrderTemplate)
            .WithMany(x => x.Statuses)
            .HasForeignKey(x => x.OrderTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.OrderTemplateId);

        builder.HasIndex(x => new { x.OrderTemplateId, x.Name })
            .IsUnique();
        
        const string column = nameof(OrderStatusEntity.IsStarted);
        builder.HasIndex(x => new { x.OrderTemplateId, x.IsStarted })
            .HasFilter($"\"{column}\" = true")
            .IsUnique();
    }
}

public class OrderStatusTransitionConfiguration : IEntityTypeConfiguration<OrderStatusTransitionEntity>
{
    public void Configure(EntityTypeBuilder<OrderStatusTransitionEntity> builder)
    {
        builder.ToTable("order_status_transitions");

        builder.HasKey(x => new { x.FromStatusId, x.ToStatusId });

        builder.HasOne(x => x.FromStatus)
            .WithMany(s => s.TransitionsFrom)
            .HasForeignKey(x => x.FromStatusId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ToStatus)
            .WithMany(s => s.TransitionsTo)
            .HasForeignKey(x => x.ToStatusId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
