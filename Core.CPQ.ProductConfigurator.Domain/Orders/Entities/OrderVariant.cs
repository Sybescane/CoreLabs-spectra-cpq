using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

public class OrderVariant
{
    private OrderVariant()
    {
    }

    private OrderVariant(
        Guid id,
        Guid companyId,
        Guid orderId,
        bool isPriority)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Variant id is empty", nameof(id));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (orderId == Guid.Empty)
            throw new ArgumentException("Order id is empty", nameof(orderId));

        Id = id;
        CompanyId = companyId;
        OrderId = orderId;
        IsPriority = isPriority;
    }

    public Guid Id { get; private set; }

    public Guid CompanyId { get; private set; }

    public Guid OrderId { get; private set; }

    public bool IsPriority { get; private set; }

    public static OrderVariant Create(
        Guid companyId,
        Guid orderId,
        bool isPriority = false)
    {
        return new OrderVariant(
            Guid.NewGuid(),
            companyId,
            orderId,
            isPriority);
    }

    public static OrderVariant Restore(
        Guid id,
        Guid companyId,
        Guid orderId,
        bool isPriority)
    {
        return new OrderVariant(
            id,
            companyId,
            orderId,
            isPriority);
    }

    public OrderVariant Copy()
    {
        return new OrderVariant(
            Guid.NewGuid(),
            CompanyId,
            OrderId,
            isPriority: false);
    }

    public OrderVariantCopy CopyWithProducts(
        IReadOnlyCollection<Product> products,
        IReadOnlyCollection<FieldValue> fieldValues,
        Guid membershipId)
    {
        if (products is null)
            throw new ArgumentNullException(nameof(products));

        if (fieldValues is null)
            throw new ArgumentNullException(nameof(fieldValues));

        if (membershipId == Guid.Empty)
            throw new ArgumentException("Membership id is empty", nameof(membershipId));

        var copiedVariant = Copy();
        var copiedProducts = new List<Product>(products.Count);
        var copiedProductsBySourceId = new Dictionary<Guid, Product>();

        foreach (var product in products)
        {
            EnsureProductBelongsToVariant(product);

            var copiedProduct = product.CopyToVariant(copiedVariant.Id, membershipId);

            copiedProducts.Add(copiedProduct);
            copiedProductsBySourceId.Add(product.Id, copiedProduct);
        }

        var copiedFieldValues = new List<FieldValue>();

        foreach (var fieldValue in fieldValues)
        {
            EnsureFieldValueBelongsToProducts(
                fieldValue,
                copiedProductsBySourceId);

            var copiedProduct = copiedProductsBySourceId[fieldValue.OwnerId];
            copiedFieldValues.Add(fieldValue.CopyToProduct(copiedProduct.Id));
        }

        return new OrderVariantCopy(
            copiedVariant,
            copiedProducts,
            copiedFieldValues);
    }

    private void EnsureProductBelongsToVariant(Product product)
    {
        if (product.CompanyId != CompanyId)
            throw new InvalidOperationException("Product belongs to another company");

        if (product.OrderId != OrderId)
            throw new InvalidOperationException("Product belongs to another order");

        if (product.VariantId != Id)
            throw new InvalidOperationException("Product belongs to another variant");
    }

    private void EnsureFieldValueBelongsToProducts(
        FieldValue fieldValue,
        IReadOnlyDictionary<Guid, Product> copiedProductsBySourceId)
    {
        if (fieldValue.CompanyId != CompanyId)
            throw new InvalidOperationException("Field value belongs to another company");

        if (fieldValue.OwnerType != FieldValueOwnerType.Product)
            throw new InvalidOperationException("Field value does not belong to product");

        if (!copiedProductsBySourceId.ContainsKey(fieldValue.OwnerId))
            throw new InvalidOperationException("Field value belongs to another product");
    }

    public void SetPriority()
    {
        IsPriority = true;
    }

    public void ResetPriority()
    {
        IsPriority = false;
    }

    public static OrderVariant SetPriority(
        IReadOnlyCollection<OrderVariant> variants,
        Guid priorityVariantId)
    {
        if (variants is null)
            throw new ArgumentNullException(nameof(variants));

        if (priorityVariantId == Guid.Empty)
            throw new ArgumentException("Priority variant id is empty", nameof(priorityVariantId));

        var priorityVariant = variants.FirstOrDefault(x => x.Id == priorityVariantId)
                              ?? throw new InvalidOperationException("Priority variant was not found");

        foreach (var variant in variants)
        {
            if (variant.CompanyId != priorityVariant.CompanyId)
                throw new InvalidOperationException("Variants belong to different companies");

            if (variant.OrderId != priorityVariant.OrderId)
                throw new InvalidOperationException("Variants belong to different orders");

            variant.ResetPriority();
        }

        priorityVariant.SetPriority();

        return priorityVariant;
    }
}
