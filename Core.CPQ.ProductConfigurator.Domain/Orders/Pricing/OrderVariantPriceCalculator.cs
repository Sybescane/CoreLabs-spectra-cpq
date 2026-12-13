using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;

public sealed class OrderVariantPriceCalculator(
    ProductPriceCalculator productPriceCalculator,
    ProductPricingContextFactory contextFactory)
{
    public OrderVariantPricingResult Calculate(
        OrderVariant variant,
        IReadOnlyCollection<Product> products,
        IReadOnlyCollection<ProductTemplate> templates,
        IReadOnlyCollection<FieldValue> fieldValues)
    {
        if (variant is null)
            throw new ArgumentNullException(nameof(variant));

        if (products is null)
            throw new ArgumentNullException(nameof(products));

        if (templates is null)
            throw new ArgumentNullException(nameof(templates));

        if (fieldValues is null)
            throw new ArgumentNullException(nameof(fieldValues));

        EnsureFieldValuesBelongToProducts(variant, products, fieldValues);

        var templatesById = templates.ToDictionary(x => x.Id);
        var fieldsByProductId = fieldValues
            .GroupBy(x => x.OwnerId)
            .ToDictionary(x => x.Key, x => (IReadOnlyCollection<FieldValue>)x.ToList());

        var result = new List<OrderVariantProductPricingResult>(products.Count);
        double totalAmount = 0;

        foreach (var product in products)
        {
            EnsureProductBelongsToVariant(variant, product);

            if (!templatesById.TryGetValue(product.ProductTemplateId, out var template))
                throw new InvalidOperationException($"Product template {product.ProductTemplateId} not found");

            var productFields = fieldsByProductId.GetValueOrDefault(product.Id) ?? [];
            var context = contextFactory.Create(template, product, productFields);
            var price = productPriceCalculator.TryCalculate(context);

            totalAmount += price.TotalPrice ?? 0;

            result.Add(new OrderVariantProductPricingResult(
                product,
                template,
                productFields,
                price));
        }

        return new OrderVariantPricingResult(
            variant.Id,
            variant.IsPriority,
            result,
            totalAmount);
    }

    private static void EnsureProductBelongsToVariant(OrderVariant variant, Product product)
    {
        if (product.CompanyId != variant.CompanyId)
            throw new InvalidOperationException("Product belongs to another company");

        if (product.OrderId != variant.OrderId)
            throw new InvalidOperationException("Product belongs to another order");

        if (product.VariantId != variant.Id)
            throw new InvalidOperationException("Product belongs to another variant");
    }

    private static void EnsureFieldValuesBelongToProducts(
        OrderVariant variant,
        IReadOnlyCollection<Product> products,
        IReadOnlyCollection<FieldValue> fieldValues)
    {
        var productIds = products.Select(x => x.Id).ToHashSet();

        foreach (var fieldValue in fieldValues)
        {
            if (fieldValue.CompanyId != variant.CompanyId)
                throw new InvalidOperationException("Field value belongs to another company");

            if (fieldValue.OwnerType != FieldValueOwnerType.Product)
                throw new InvalidOperationException("Field value does not belong to product");

            if (!productIds.Contains(fieldValue.OwnerId))
                throw new InvalidOperationException("Field value belongs to another product");
        }
    }
}
