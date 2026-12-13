using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class OrderEntity : CompanyEntity, IAuditable
{
    public int Number { get; set; }

    public Guid TemplateId { get; set; }

    public OrderTemplateEntity Template { get; set; } = null!;

    public Guid CurrentStatusId { get; set; }

    public OrderStatusEntity CurrentStatus { get; set; } = null!;

    public required Audit AuditInfo { get; set; }

    public List<OrderCommentEntity> Comments { get; set; } = [];

    public List<OrderVariantEntity> Variants { get; set; } = [];

    public List<FieldValueEntity> FieldValues { get; set; } = [];
}
