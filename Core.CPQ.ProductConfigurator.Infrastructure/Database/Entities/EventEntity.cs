using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class EventEntity : CompanyEntity, IAuditable
{
    public Guid TemplateId { get; set; }

    public EventTemplateEntity Template { get; set; } = null!;

    public Guid CurrentStatusId { get; set; }

    public EventStatusEntity CurrentStatus { get; set; } = null!;

    public required string EventName { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime EndsAt { get; set; }

    public Guid? ExecutorId { get; set; }

    public required string DataJson { get; set; }

    public required Audit AuditInfo { get; set; }
}
