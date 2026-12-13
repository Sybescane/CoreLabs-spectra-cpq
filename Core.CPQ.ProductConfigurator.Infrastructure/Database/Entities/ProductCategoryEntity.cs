using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class ProductCategoryEntity : CompanyEntity
{
    public required string Name { get; set; }

    public Guid? ParentCategoryId { get; set; }

    public ProductCategoryEntity? ParentCategory { get; set; }

    public List<ProductCategoryEntity> Children { get; set; } = [];
}