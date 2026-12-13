using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class EventTemplateFieldConfiguration : IEntityTypeConfiguration<EventTemplateFieldEntity>
{
    public void Configure(EntityTypeBuilder<EventTemplateFieldEntity> builder)
    {
        builder.ToTable("event_template_fields");

        builder.ConfigureFieldDefinition();

        builder.HasOne(x => x.EventTemplate)
            .WithMany(x => x.Fields)
            .HasForeignKey(x => x.EventTemplateId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.EventTemplateId, x.Key })
            .IsUnique();

        builder.HasIndex(x => new { x.EventTemplateId, x.Order });
    }
}
