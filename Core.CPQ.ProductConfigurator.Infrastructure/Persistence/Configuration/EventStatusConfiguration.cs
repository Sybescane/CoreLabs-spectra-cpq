using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class EventStatusConfiguration : IEntityTypeConfiguration<EventStatusEntity>
{
    public void Configure(EntityTypeBuilder<EventStatusEntity> builder)
    {
        builder.ToTable("event_statuses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Color)
            .IsRequired()
            .HasMaxLength(60);

        builder.HasOne(x => x.EventTemplate)
            .WithMany(x => x.Statuses)
            .HasForeignKey(x => x.EventTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.EventTemplateId);

        builder.HasIndex(x => new { x.EventTemplateId, x.Name })
            .IsUnique();

        const string column = nameof(EventStatusEntity.IsStarted);
        builder.HasIndex(x => new { x.EventTemplateId, x.IsStarted })
            .HasFilter($"\"{column}\" = true")
            .IsUnique();
    }
}

public class EventStatusTransitionConfiguration : IEntityTypeConfiguration<EventStatusTransitionEntity>
{
    public void Configure(EntityTypeBuilder<EventStatusTransitionEntity> builder)
    {
        builder.ToTable("event_status_transitions");

        builder.HasKey(x => new { x.FromStatusId, x.ToStatusId });

        builder.HasOne(x => x.FromStatus)
            .WithMany(x => x.TransitionsFrom)
            .HasForeignKey(x => x.FromStatusId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ToStatus)
            .WithMany(x => x.TransitionsTo)
            .HasForeignKey(x => x.ToStatusId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
