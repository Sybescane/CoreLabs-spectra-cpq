using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class ProductTemplateEntity : CompanyEntity
{
    public required string Name { get; set; }

    public Guid CategoryId { get; set; }

    public ProductCategoryEntity Category { get; set; } = null!;

    public int Version { get; set; }

    public List<ProductTemplateFieldEntity> Fields { get; set; } = [];

    public List<ProductDependencyRuleEntity> DependencyRules { get; set; } = [];

    public List<ProductDependencyRuleEntity> IncomingDependencyRules { get; set; } = [];

    public ProductPricingDefinitionEntity Pricing { get; set; } = new();

    public List<ProductEntity> Products { get; set; } = [];
}
