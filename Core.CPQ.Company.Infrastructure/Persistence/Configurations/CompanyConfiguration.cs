using CompanyEntity = Core.CPQ.Company.Domain.Entities.Company;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.Company.Infrastructure.Persistence.Configurations;

public class CompanyConfiguration : IEntityTypeConfiguration<CompanyEntity>
{
    public void Configure(EntityTypeBuilder<CompanyEntity> builder)
    {
        builder.ToTable("companies");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.Inn)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.MaxWorkerCount)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.TariffPlan)
            .IsRequired();

        builder.Property(x => x.SystemFeatures)
            .HasColumnType("text[]");

        builder.HasIndex(x => x.Inn)
            .IsUnique();

        builder.OwnsOne(x => x.AuditInfo);
    }
}
