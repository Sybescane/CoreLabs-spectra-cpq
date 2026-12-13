using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates.DependencyRules;

internal class ProductTemplateDependencyService(
    IProductTemplateRepository templateRepo,
    IProductDependencyRuleRepository ruleRepo,
    IProductConfiguratorUnitOfWork uow,
    IFormulaSyntaxValidator formulaSyntaxValidator)
    : IProductTemplateDependencyService
{
    public async Task<ProductDependencyRuleResponse> AddRuleAsync(
        Guid templateId,
        CreateProductDependencyRuleRequest request,
        CancellationToken ct)
    {
        var template = await templateRepo.GetByIdAsync(templateId, ct)
            ?? throw new NotFoundException<ProductTemplate>(templateId);

        _ = await templateRepo.GetByIdAsync(request.TargetProductTemplateId, ct)
            ?? throw new NotFoundException<ProductTemplate>(request.TargetProductTemplateId);

        if (templateId == request.TargetProductTemplateId)
            throw new ValidationException("Шаблон не может зависеть сам от себя.");

        var allowedVariables = PricingVariableProvider
            .BuildAllowedVariables(template)
            .Select(v => v.Key)
            .ToList();

        ValidateFormula(request.QuantityFormula, allowedVariables);

        if (!string.IsNullOrWhiteSpace(request.ConditionFormula))
            ValidateFormula(request.ConditionFormula, allowedVariables);

        var rule = ProductDependencyRule.Create(
            templateId,
            request.TargetProductTemplateId,
            request.QuantityFormula,
            request.ConditionFormula);

        await ruleRepo.AddAsync(rule, ct);
        await uow.SaveChangesAsync(ct);

        return ProductDependencyRuleMapper.ToResponse(rule);
    }

    public async Task DeleteRuleAsync(
        Guid templateId,
        Guid ruleId,
        CancellationToken ct)
    {
        // можно добавить проверку, что правило принадлежит шаблону
        var rule = await ruleRepo.GetByIdAsync(ruleId, ct)
            ?? throw new NotFoundException<ProductDependencyRule>(ruleId);

        if (rule.ProductTemplateId != templateId)
            throw new ValidationException("Правило не принадлежит шаблону");

        await ruleRepo.DeleteAsync(ruleId, ct);
    }

    public async Task<List<ProductDependencyRuleResponse>> GetRulesAsync(
        Guid templateId,
        CancellationToken ct)
    {
        var rules = await ruleRepo.GetByTemplateId(templateId, ct);

        return ProductDependencyRuleMapper.ToResponseList(rules);
    }

    private void ValidateFormula(
        string formula,
        IReadOnlyCollection<string> allowedVariables)
    {
        if (string.IsNullOrWhiteSpace(formula))
            throw new ValidationException("Formula cannot be empty.");

        var validation = FormulaValidator.Validate(
            formula,
            allowedVariables);

        if (!validation.IsValid)
            throw new ValidationException(string.Join(", ", validation.Errors));

        var syntaxValidation = formulaSyntaxValidator.ValidateSyntax(formula);

        if (!syntaxValidation.IsValid)
            throw new ValidationException(string.Join(", ", syntaxValidation.Errors));
    }
}
