namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class OrderStatusTransitionEntity
{
    public Guid FromStatusId { get; set; }

    public OrderStatusEntity FromStatus { get; set; } = null!;

    public Guid ToStatusId { get; set; }

    public OrderStatusEntity ToStatus { get; set; } = null!;
}
