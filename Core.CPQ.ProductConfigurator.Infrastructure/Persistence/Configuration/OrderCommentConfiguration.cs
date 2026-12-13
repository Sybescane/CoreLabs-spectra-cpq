using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public class OrderCommentConfiguration : IEntityTypeConfiguration<OrderCommentEntity>
{
    public void Configure(EntityTypeBuilder<OrderCommentEntity> builder)
    {
        builder.ToTable("order_comments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderId).IsRequired();
        builder.Property(x => x.ContentJson).IsRequired();
        builder.Property(x => x.AuthorId).IsRequired().HasMaxLength(100);
        builder.Property(x => x.AuthorName).HasMaxLength(200);

        builder.HasIndex(x => x.OrderId);
        builder.HasIndex(x => x.CompanyId);
        builder.HasIndex(x => new { x.OrderId, x.CreatedAt });
    }
}

