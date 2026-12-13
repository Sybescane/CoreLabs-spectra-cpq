using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class EventTemplateEntity : CompanyEntity, IAuditable
{
    public required string Name { get; set; }

    public string? Description { get; set; }

    public int Version { get; set; }

    public bool IsDefault { get; set; }

    public List<EventTemplateFieldEntity> Fields { get; set; } = [];

    public List<EventStatusEntity> Statuses { get; set; } = [];

    public List<EventEntity> Events { get; set; } = [];

    public required Audit AuditInfo { get; set; }
}
