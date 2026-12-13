using Core.CPQ.WebPrices.Domain.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping configuration для строк WebPrices-задачи.
/// </summary>
internal sealed class WebPriceJobItemConfiguration : IEntityTypeConfiguration<WebPriceJobItem>
{
    /// <summary>
    /// Настраивает EF Core mapping для строки WebPrices-задачи.
    /// </summary>
    public void Configure(EntityTypeBuilder<WebPriceJobItem> builder)
    {
        builder.ToTable("web_price_job_items");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.JobId)
            .IsRequired();

        builder.Property(x => x.QueryResultId)
            .IsRequired();

        builder.Property(x => x.RowNumber)
            .IsRequired();

        builder.Property(x => x.ProductId)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Error)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(x => x.Attempts)
            .IsRequired();

        builder
            .HasOne<WebPriceQueryResult>()
            .WithMany()
            .HasForeignKey(x => x.QueryResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.JobId);
        builder.HasIndex(x => x.QueryResultId);
        builder.HasIndex(x => new { x.JobId, x.QueryResultId });
        builder.HasIndex(x => new { x.JobId, x.RowNumber })
            .IsUnique();
        builder.HasIndex(x => x.Status);
    }
}
