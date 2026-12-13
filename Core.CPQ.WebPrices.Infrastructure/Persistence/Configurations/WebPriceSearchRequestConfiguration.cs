using Core.CPQ.WebPrices.Domain.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping configuration для таблицы WebPrices.
/// </summary>
internal sealed class WebPriceSearchRequestConfiguration : IEntityTypeConfiguration<WebPriceSearchRequest>
{
    /// <summary>
    /// Настраивает EF Core mapping для сущности WebPrices.
    /// </summary>
    public void Configure(EntityTypeBuilder<WebPriceSearchRequest> builder)
    {
        builder.ToTable("web_price_search_requests");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.JobId)
            .IsRequired();

        builder.Property(x => x.JobItemId)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Query)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.MaxLinks)
            .IsRequired();

        builder.Property(x => x.OperationId)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.LinksJson)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.Error)
            .IsRequired()
            .HasMaxLength(4000);

        builder.HasIndex(x => x.JobId);
        builder.HasIndex(x => x.JobItemId);
        builder.HasIndex(x => new { x.Status, x.NextPollAt });
        builder.HasIndex(x => x.OperationId);
        builder.HasIndex(x => new { x.JobItemId, x.Status });
    }
}
