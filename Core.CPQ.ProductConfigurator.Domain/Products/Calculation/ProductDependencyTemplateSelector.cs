namespace Core.CPQ.ProductConfigurator.Domain.Products.Calculation;

public static class ProductDependencyTemplateSelector
{
    public static IReadOnlyCollection<Guid> GetRequiredTargetTemplateIds(
        IReadOnlyCollection<ProductTemplate> templates,
        IReadOnlyCollection<Guid> excludedTemplateIds)
    {
        if (templates is null)
            throw new ArgumentNullException(nameof(templates));

        if (excludedTemplateIds is null)
            throw new ArgumentNullException(nameof(excludedTemplateIds));

        return templates
            .SelectMany(x => x.DependencyRules)
            .Select(x => x.TargetProductTemplateId)
            .Distinct()
            .Except(excludedTemplateIds)
            .ToArray();
    }
}
