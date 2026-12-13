using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class ProductEntity : CompanyEntity, IAuditable
{
    public required Guid OrderId { get; set; }

    public OrderEntity Order { get; set; } = null!;

    public required Guid VariantId { get; set; }

    public OrderVariantEntity Variant { get; set; } = null!;

    public required Guid ProductTemplateId { get; set; }

    public ProductTemplateEntity ProductTemplate { get; set; } = null!;

    public int Quantity { get; set; }

    public required Audit AuditInfo { get; set; }
}