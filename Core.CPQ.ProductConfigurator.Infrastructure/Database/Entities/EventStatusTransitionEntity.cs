namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class EventStatusTransitionEntity
{
    public Guid FromStatusId { get; set; }

    public EventStatusEntity FromStatus { get; set; } = null!;

    public Guid ToStatusId { get; set; }

    public EventStatusEntity ToStatus { get; set; } = null!;
}
