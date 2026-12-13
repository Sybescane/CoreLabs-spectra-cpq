using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

public sealed record OrderVariantCopy(
    OrderVariant Variant,
    IReadOnlyCollection<Product> Products,
    IReadOnlyCollection<FieldValue> FieldValues);
