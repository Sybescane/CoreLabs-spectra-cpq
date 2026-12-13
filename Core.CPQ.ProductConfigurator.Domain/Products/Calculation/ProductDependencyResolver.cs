using Core.CPQ.ProductConfigurator.Domain.Products.Dependencies;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Calculation;

public sealed class ProductDependencyResolver(
    DependencyQuantityCalculator dependencyQuantityCalculator,
    ProductPriceCalculator productPriceCalculator)
{
    public IReadOnlyCollection<RelatedProductCalculationResult> Resolve(
        ProductTemplate sourceTemplate,
        PricingCalculationContext sourceContext,
        IReadOnlyDictionary<Guid, ProductTemplate> templatesById)
    {
        if (sourceTemplate is null)
            throw new ArgumentNullException(nameof(sourceTemplate));

        if (sourceContext is null)
            throw new ArgumentNullException(nameof(sourceContext));

        if (templatesById is null)
            throw new ArgumentNullException(nameof(templatesById));

        if (sourceTemplate.DependencyRules.Count == 0)
            return [];

        var result = new List<RelatedProductCalculationResult>();

        foreach (var rule in sourceTemplate.DependencyRules)
        {
            if (rule.ProductTemplateId != sourceTemplate.Id)
                throw new InvalidOperationException("Dependency rule belongs to another product template");

            if (!templatesById.TryGetValue(rule.TargetProductTemplateId, out var targetTemplate))
                throw new InvalidOperationException($"Target product template {rule.TargetProductTemplateId} not found");

            var quantity = dependencyQuantityCalculator.EvaluateQuantity(
                rule,
                sourceContext.FormulaVariables);

            if (!quantity.IsSuccess || quantity.Quantity <= 0)
                continue;

            var relatedContext = new PricingCalculationContext(
                targetTemplate.Pricing,
                quantity.Quantity,
                FormulaVariables.Empty);

            var price = productPriceCalculator.TryCalculate(relatedContext);

            result.Add(new RelatedProductCalculationResult(
                rule.Id,
                targetTemplate,
                quantity.Quantity,
                price));
        }

        return result;
    }
}
