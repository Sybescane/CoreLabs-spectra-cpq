using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class OrderFormEntity : Entity
{
    public Guid OrderTemplateId { get; set; }

    public OrderTemplateEntity OrderTemplate { get; set; } = null!;

    public required string Name { get; set; }

    public int Order { get; set; }

    public List<OrderFormFieldEntity> Fields { get; set; } = [];
}
