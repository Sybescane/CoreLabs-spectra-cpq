using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.Products.Calculation;

public sealed class ProductSetCalculator(
    ProductPricingContextFactory pricingContextFactory,
    ProductPriceCalculator productPriceCalculator,
    ProductDependencyResolver dependencyResolver)
{
    public ProductSetCalculationResult Calculate(
        IReadOnlyCollection<Product> products,
        IReadOnlyCollection<ProductTemplate> templates,
        IReadOnlyCollection<FieldValue> fieldValues)
    {
        if (products is null)
            throw new ArgumentNullException(nameof(products));

        if (templates is null)
            throw new ArgumentNullException(nameof(templates));

        if (fieldValues is null)
            throw new ArgumentNullException(nameof(fieldValues));

        EnsureFieldValuesBelongToProducts(products, fieldValues);

        var templatesById = templates.ToDictionary(x => x.Id);
        var fieldValuesByProduct = fieldValues
            .GroupBy(x => x.OwnerId)
            .ToDictionary(x => x.Key, x => (IReadOnlyCollection<FieldValue>)x.ToList());

        var result = new List<ProductCalculationResult>(products.Count);

        foreach (var product in products)
        {
            if (!templatesById.TryGetValue(product.ProductTemplateId, out var template))
                throw new InvalidOperationException($"Product template {product.ProductTemplateId} not found");

            var fields = fieldValuesByProduct.GetValueOrDefault(product.Id) ?? [];
            var context = pricingContextFactory.Create(template, product, fields);
            var price = productPriceCalculator.TryCalculate(context);
            var relatedProducts = dependencyResolver.Resolve(template, context, templatesById);

            result.Add(new ProductCalculationResult(
                product,
                template,
                fields,
                price,
                relatedProducts));
        }

        return new ProductSetCalculationResult(result);
    }

    private static void EnsureFieldValuesBelongToProducts(
        IReadOnlyCollection<Product> products,
        IReadOnlyCollection<FieldValue> fieldValues)
    {
        var productsById = products.ToDictionary(x => x.Id);

        foreach (var fieldValue in fieldValues)
        {
            if (fieldValue.OwnerType != FieldValueOwnerType.Product)
                throw new InvalidOperationException("Field value does not belong to product");

            if (!productsById.TryGetValue(fieldValue.OwnerId, out var product))
                throw new InvalidOperationException("Field value belongs to another product");

            if (fieldValue.CompanyId != product.CompanyId)
                throw new InvalidOperationException("Field value belongs to another company");
        }
    }
}
