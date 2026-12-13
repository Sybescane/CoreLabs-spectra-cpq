using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class EventStatusEntity : CompanyEntity
{
    public Guid EventTemplateId { get; set; }

    public EventTemplateEntity EventTemplate { get; set; } = null!;

    public required string Name { get; set; }

    public required string Color { get; set; }

    public bool IsStarted { get; set; }

    public bool IsFinal { get; set; }

    public List<EventEntity> Events { get; set; } = [];

    public List<EventStatusTransitionEntity> TransitionsFrom { get; set; } = [];

    public List<EventStatusTransitionEntity> TransitionsTo { get; set; } = [];
}
