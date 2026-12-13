using Core.CPQ.WebPrices.Domain.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping configuration для таблицы WebPrices.
/// </summary>
internal sealed class WebPriceJobConfiguration : IEntityTypeConfiguration<WebPriceJob>
{
    /// <summary>
    /// Настраивает EF Core mapping для сущности WebPrices.
    /// </summary>
    public void Configure(EntityTypeBuilder<WebPriceJob> builder)
    {
        builder.ToTable("web_price_jobs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CompanyId)
            .IsRequired();

        builder.Property(x => x.OriginalFileName)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.SourceObjectName)
            .IsRequired()
            .HasMaxLength(1024);

        builder.Property(x => x.ResultObjectName)
            .IsRequired()
            .HasMaxLength(1024);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.MaxLinks)
            .IsRequired();

        builder.Property(x => x.SearchMode)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.ProductColumn)
            .HasMaxLength(200);

        builder.Property(x => x.LastError)
            .IsRequired()
            .HasMaxLength(4000);

        builder.OwnsOne(x => x.AuditInfo);

        builder
            .HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder
            .HasMany(x => x.QueryResults)
            .WithOne()
            .HasForeignKey(x => x.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(x => x.QueryResults)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => x.Status);
        builder.HasIndex(x => x.SearchMode);
    }
}
