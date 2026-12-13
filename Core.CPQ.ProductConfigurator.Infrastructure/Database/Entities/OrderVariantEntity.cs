using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class OrderVariantEntity : CompanyEntity
{
    public Guid OrderId { get; set; }

    public OrderEntity Order { get; set; } = null!;

    public bool IsPriority { get; set; }

    public List<ProductEntity> Products { get; set; } = [];
}
