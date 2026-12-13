using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Fields;

namespace Core.CPQ.ProductConfigurator.Domain.Products;

public class Product : DomainEntity, IFieldValueOwner
{
    private Product()
    {
    }

    public Product(
        Guid id,
        Guid companyId,
        Guid orderId,
        Guid variantId,
        Guid productTemplateId,
        int quantity,
        AuditInfo auditInfo)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Product id is empty", nameof(id));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (orderId == Guid.Empty)
            throw new ArgumentException("Order id is empty", nameof(orderId));

        if (variantId == Guid.Empty)
            throw new ArgumentException("Variant id is empty", nameof(variantId));

        if (productTemplateId == Guid.Empty)
            throw new ArgumentException("Product template id is empty", nameof(productTemplateId));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        Id = id;
        CompanyId = companyId;
        OrderId = orderId;
        VariantId = variantId;
        ProductTemplateId = productTemplateId;
        Quantity = quantity;
        AuditInfo = auditInfo ?? throw new ArgumentNullException(nameof(auditInfo));
    }

    public Guid CompanyId { get; private set; }

    public Guid OrderId { get; private set; }

    public Guid VariantId { get; private set; }

    public Guid ProductTemplateId { get; private set; }

    public int Quantity { get; private set; }

    public AuditInfo AuditInfo { get; private set; } = null!;

    public FieldValueOwnerType FieldValueOwnerType => global::Core.CPQ.ProductConfigurator.Domain.Fields.FieldValueOwnerType.Product;

    public static Product Create(
        Guid companyId,
        Guid orderId,
        Guid variantId,
        ProductTemplate productTemplate,
        int quantity,
        Guid membershipId)
    {
        if (productTemplate is null)
            throw new ArgumentNullException(nameof(productTemplate));

        if (productTemplate.CompanyId != companyId)
            throw new InvalidOperationException("Product template belongs to another company");

        return new Product(
            id: Guid.NewGuid(),
            companyId: companyId,
            orderId: orderId,
            variantId: variantId,
            productTemplateId: productTemplate.Id,
            quantity: quantity,
            auditInfo: AuditInfo.Create(membershipId));
    }

    public static Product Create(
        Guid companyId,
        Guid orderId,
        Guid variantId,
        Guid productTemplateId,
        int quantity,
        Guid membershipId)
    {
        return new Product(
            id: Guid.NewGuid(),
            companyId: companyId,
            orderId: orderId,
            variantId: variantId,
            productTemplateId: productTemplateId,
            quantity: quantity,
            auditInfo: AuditInfo.Create(membershipId));
    }

    public static Product Restore(
        Guid id,
        Guid companyId,
        Guid orderId,
        Guid variantId,
        Guid productTemplateId,
        int quantity,
        AuditInfo auditInfo)
    {
        return new Product(
            id,
            companyId,
            orderId,
            variantId,
            productTemplateId,
            quantity,
            auditInfo);
    }

    public Product CopyToVariant(Guid variantId, Guid membershipId)
    {
        return new Product(
            id: Guid.NewGuid(),
            companyId: CompanyId,
            orderId: OrderId,
            variantId: variantId,
            productTemplateId: ProductTemplateId,
            quantity: Quantity,
            auditInfo: AuditInfo.Create(membershipId));
    }

    public void ChangeQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        Quantity = quantity;
    }

    public void Touch(Guid membershipId)
    {
        AuditInfo.Touch(membershipId);
    }

    public void MoveToVariant(Guid variantId)
    {
        if (variantId == Guid.Empty)
            throw new ArgumentException("Variant id is empty", nameof(variantId));

        VariantId = variantId;
    }
}
