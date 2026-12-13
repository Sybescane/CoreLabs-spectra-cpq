using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class OrderTemplateEntity : CompanyEntity, IAuditable
{
    public required string Name { get; set; }

    public string? Description { get; set; }

    public int Version { get; set; }

    public bool IsDefault { get; set; }

    public List<OrderFormEntity> Forms { get; set; } = [];

    public List<OrderStatusEntity> Statuses { get; set; } = [];

    public List<OrderEntity> Orders { get; set; } = [];

    public required Audit AuditInfo { get; set; }
}
