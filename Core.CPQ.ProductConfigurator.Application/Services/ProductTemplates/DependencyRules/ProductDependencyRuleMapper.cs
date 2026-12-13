using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates.DependencyRules;

internal static class ProductDependencyRuleMapper
{
    public static ProductDependencyRuleResponse ToResponse(
        ProductDependencyRule rule)
    {
        return new ProductDependencyRuleResponse
        {
            Id = rule.Id,
            TargetProductTemplateId = rule.TargetProductTemplateId,
            QuantityFormula = rule.QuantityFormula,
            ConditionFormula = rule.ConditionFormula
        };
    }

    public static List<ProductDependencyRuleResponse> ToResponseList(
        IReadOnlyCollection<ProductDependencyRule> rules)
    {
        if ( rules.Count == 0)
            return [];

        return rules
            .Select(ToResponse)
            .ToList();
    }
}
