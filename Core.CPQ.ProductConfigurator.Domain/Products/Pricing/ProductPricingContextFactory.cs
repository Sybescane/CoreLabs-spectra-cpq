using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed class ProductPricingContextFactory
{
    public PricingCalculationContext Create(
        ProductTemplate template,
        Product product,
        IReadOnlyCollection<FieldValue> fieldValues)
    {
        if (template is null)
            throw new ArgumentNullException(nameof(template));

        if (product is null)
            throw new ArgumentNullException(nameof(product));

        if (fieldValues is null)
            throw new ArgumentNullException(nameof(fieldValues));

        EnsureProductCanUseTemplate(product, template);

        var valuesByFieldId = fieldValues.ToDictionary(x => x.FieldId);

        var variables = new Dictionary<string, object?>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var field in template.Fields)
        {
            if (!valuesByFieldId.TryGetValue(field.Id, out var value))
                continue;

            EnsureFieldValueBelongsToProduct(product, value);

            variables[PricingVariableProvider.NormalizeKey(field.Key)] =
                value.GetValue();
        }

        return new PricingCalculationContext(
            template.Pricing,
            product.Quantity,
            new FormulaVariables(variables));
    }

    private static void EnsureProductCanUseTemplate(Product product, ProductTemplate template)
    {
        if (product.CompanyId != template.CompanyId)
            throw new InvalidOperationException("Product and template belong to different companies");

        if (product.ProductTemplateId != template.Id)
            throw new InvalidOperationException("Product uses another template");
    }

    private static void EnsureFieldValueBelongsToProduct(Product product, FieldValue fieldValue)
    {
        if (fieldValue.CompanyId != product.CompanyId)
            throw new InvalidOperationException("Field value belongs to another company");

        if (fieldValue.OwnerType != FieldValueOwnerType.Product)
            throw new InvalidOperationException("Field value does not belong to product");

        if (fieldValue.OwnerId != product.Id)
            throw new InvalidOperationException("Field value belongs to another product");
    }
}
