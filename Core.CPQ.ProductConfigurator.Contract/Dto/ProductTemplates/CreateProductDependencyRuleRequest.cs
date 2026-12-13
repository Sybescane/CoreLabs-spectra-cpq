namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;

public record CreateProductDependencyRuleRequest
{
    public required Guid TargetProductTemplateId { get; init; }

    public required string QuantityFormula { get; init; } = null!;

    public string? ConditionFormula { get; init; }
}
