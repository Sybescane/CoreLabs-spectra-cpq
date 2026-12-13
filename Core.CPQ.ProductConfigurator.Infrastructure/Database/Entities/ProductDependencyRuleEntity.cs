using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class ProductDependencyRuleEntity : Entity
{
    public Guid ProductTemplateId { get; set; }

    public ProductTemplateEntity ProductTemplate { get; set; } = null!;

    public Guid TargetProductTemplateId { get; set; }

    public ProductTemplateEntity TargetProductTemplate { get; set; } = null!;

    public required string QuantityFormula { get; set; }

    public string? ConditionFormula { get; set; }
}
