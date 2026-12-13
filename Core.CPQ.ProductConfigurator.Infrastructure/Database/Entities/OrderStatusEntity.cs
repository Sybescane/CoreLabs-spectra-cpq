using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class OrderStatusEntity : CompanyEntity
{
    public Guid OrderTemplateId { get; set; }

    public OrderTemplateEntity OrderTemplate { get; set; } = null!;

    public required string Name { get; set; }

    public required string Color { get; set; }

    public bool IsStarted { get; set; }

    public bool IsFinal { get; set; }

    public List<OrderEntity> Orders { get; set; } = [];

    public List<OrderStatusTransitionEntity> TransitionsFrom { get; set; } = [];

    public List<OrderStatusTransitionEntity> TransitionsTo { get; set; } = [];
}
