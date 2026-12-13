using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class EventConfiguration : IEntityTypeConfiguration<EventEntity>
{
    public void Configure(EntityTypeBuilder<EventEntity> builder)
    {
        builder.ToTable("events");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EventName)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.DataJson)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.EndsAt)
            .IsRequired();

        builder.Property(x => x.ExecutorId);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.TemplateId);
        builder.HasIndex(x => new { x.CompanyId, x.StartedAt });
        builder.HasIndex(x => new { x.CompanyId, x.ExecutorId, x.StartedAt, x.EndsAt });

        builder.OwnsOne(x => x.AuditInfo);

        builder.HasOne(x => x.Template)
            .WithMany(x => x.Events)
            .HasForeignKey(x => x.TemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CurrentStatus)
            .WithMany(x => x.Events)
            .HasForeignKey(x => x.CurrentStatusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
