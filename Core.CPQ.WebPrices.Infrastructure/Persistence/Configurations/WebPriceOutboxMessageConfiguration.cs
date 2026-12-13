using Core.CPQ.WebPrices.Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping configuration для таблицы WebPrices.
/// </summary>
internal sealed class WebPriceOutboxMessageConfiguration : IEntityTypeConfiguration<WebPriceOutboxMessage>
{
    /// <summary>
    /// Настраивает EF Core mapping для сущности WebPrices.
    /// </summary>
    public void Configure(EntityTypeBuilder<WebPriceOutboxMessage> builder)
    {
        builder.ToTable("web_price_outbox_messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.MessageId)
            .IsRequired();

        builder.Property(x => x.Exchange)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.RoutingKey)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.MessageType)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.ClrType)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.Payload)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.Persistent)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.AvailableAt)
            .IsRequired();

        builder.Property(x => x.PublishAttempts)
            .IsRequired();

        builder.Property(x => x.LastError)
            .IsRequired()
            .HasMaxLength(4000);

        builder.HasIndex(x => x.MessageId)
            .IsUnique();

        builder.HasIndex(x => new { x.PublishedAt, x.AvailableAt });
    }
}
