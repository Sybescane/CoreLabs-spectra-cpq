using Core.CPQ.WebPrices.Domain.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping configuration для таблицы WebPrices.
/// </summary>
internal sealed class WebPriceQueryResultConfiguration : IEntityTypeConfiguration<WebPriceQueryResult>
{
    /// <summary>
    /// Настраивает EF Core mapping для результата уникального запроса WebPrices.
    /// </summary>
    public void Configure(EntityTypeBuilder<WebPriceQueryResult> builder)
    {
        builder.ToTable("web_price_query_results");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.JobId)
            .IsRequired();

        builder.Property(x => x.Query)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.QueryKey)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.MaxLinks)
            .IsRequired();

        builder.Property(x => x.SearchMode)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.Error)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(x => x.LinksJson)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.OperationId)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.SubmittedAt);

        builder.Property(x => x.LastPolledAt);

        builder.Property(x => x.NextPollAt);

        builder.Property(x => x.CompletedAt);

        builder.Property(x => x.ExpiresAt);

        builder.Property(x => x.PollAttempts)
            .IsRequired();

        builder
            .HasMany(x => x.Candidates)
            .WithOne()
            .HasForeignKey(x => x.QueryResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Candidates)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => x.JobId);
        builder.HasIndex(x => new { x.JobId, x.QueryKey })
            .IsUnique();
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => new { x.Status, x.NextPollAt });
        builder.HasIndex(x => x.OperationId);
        builder.HasIndex(x => x.ExpiresAt);
    }
}
