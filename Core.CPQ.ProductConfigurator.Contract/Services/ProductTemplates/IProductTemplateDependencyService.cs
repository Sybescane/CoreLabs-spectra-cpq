using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;

namespace Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;

public interface IProductTemplateDependencyService
{
    Task<ProductDependencyRuleResponse> AddRuleAsync(
        Guid templateId,
        CreateProductDependencyRuleRequest request,
        CancellationToken ct);

    Task DeleteRuleAsync(
        Guid templateId,
        Guid ruleId,
        CancellationToken ct);

    Task<List<ProductDependencyRuleResponse>> GetRulesAsync(
        Guid templateId,
        CancellationToken ct);
}
