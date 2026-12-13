using Core.CPQ.WebPrices.Domain.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping configuration для таблицы WebPrices.
/// </summary>
internal sealed class WebPriceSearchLinksConfiguration : IEntityTypeConfiguration<WebPriceSearchLinks>
{
    /// <summary>
    /// Настраивает EF Core mapping для сущности WebPrices.
    /// </summary>
    public void Configure(EntityTypeBuilder<WebPriceSearchLinks> builder)
    {
        builder.ToTable("web_price_search_links");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.JobId)
            .IsRequired();

        builder.Property(x => x.JobItemId)
            .IsRequired();

        builder.Property(x => x.LinksJson)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .IsRequired();

        builder.HasIndex(x => x.JobId);
        builder.HasIndex(x => x.JobItemId)
            .IsUnique();
    }
}
