using Core.CPQ.WebPrices.Domain.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping configuration для таблицы WebPrices.
/// </summary>
internal sealed class WebPriceJobCandidateConfiguration : IEntityTypeConfiguration<WebPriceJobCandidate>
{
    /// <summary>
    /// Настраивает EF Core mapping для сущности WebPrices.
    /// </summary>
    public void Configure(EntityTypeBuilder<WebPriceJobCandidate> builder)
    {
        builder.ToTable("web_price_job_candidates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.QueryResultId)
            .IsRequired();

        builder.Property(x => x.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.Currency)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(x => x.Unit)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.SourcePrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.SourceCurrency)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(x => x.SourceUnit)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.ConversionFactor)
            .HasPrecision(18, 6);

        builder.Property(x => x.SourceName)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.SourceDomain)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.SourceUrl)
            .IsRequired()
            .HasMaxLength(2048);

        builder.Property(x => x.SearchTitle)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.ExtractedProductName)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.ExtractionMethod)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.SourcePriority)
            .IsRequired();

        builder.Property(x => x.SourcePriorityReason)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(x => x.QueryResultId);
    }
}
