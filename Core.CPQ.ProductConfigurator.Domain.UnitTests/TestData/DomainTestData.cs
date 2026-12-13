using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

internal static class DomainTestData
{
    public static FieldSchemaValidator FieldSchemaValidator()
    {
        IFieldSchemaValidator[] schemaValidators =
        [
            new DateTimeFieldSchemaValidator(),
            new NumberFieldSchemaValidator(),
            new SelectFieldSchemaValidator(),
            new SwitchFieldSchemaValidator(),
            new TextFieldSchemaValidator(),
            new UserFieldSchemaValidator()
        ];

        var registry = new FieldConfigValidatorRegistry(
            Array.Empty<IFieldValueValidator>(),
            schemaValidators);

        return new FieldSchemaValidator(registry);
    }

    public static AuditInfo AuditInfo(Guid? membershipId = null)
    {
        return global::Core.CPQ.Framework.Common.AuditInfo.Create(membershipId ?? TestIds.MembershipId);
    }

    public static FieldDefinition FieldDefinition(
        FieldConfig? config = null,
        bool isRequired = false,
        string key = "field",
        string? name = null,
        string? description = null,
        Guid? id = null,
        int order = 0)
    {
        return global::Core.CPQ.ProductConfigurator.Domain.Fields.FieldDefinition.Restore(
            id ?? Guid.NewGuid(),
            key,
            name ?? key,
            description,
            isRequired,
            config ?? new TextFieldConfig(),
            order);
    }

    public static ProductTemplate ProductTemplate(
        Guid? id = null,
        Guid? companyId = null,
        Guid? categoryId = null,
        string name = "Window",
        int version = 1,
        ProductPricing? pricing = null,
        IEnumerable<FieldDefinition>? fields = null,
        IEnumerable<ProductDependencyRule>? dependencyRules = null)
    {
        return new global::Core.CPQ.ProductConfigurator.Domain.Products.ProductTemplate(
            id ?? Guid.NewGuid(),
            companyId ?? TestIds.CompanyId,
            categoryId ?? TestIds.CategoryId,
            name,
            version,
            pricing ?? ProductPricing.Create(),
            fields,
            dependencyRules);
    }

    public static ProductCategory ProductCategory(
        Guid? companyId = null,
        string name = "Doors",
        Guid? parentCategoryId = null)
    {
        return global::Core.CPQ.ProductConfigurator.Domain.Products.ProductCategory.Create(
            companyId ?? TestIds.CompanyId,
            name,
            parentCategoryId);
    }

    public static OrderTemplate OrderTemplate(
        Guid? companyId = null,
        string name = "Order",
        Guid? membershipId = null)
    {
        return global::Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates.OrderTemplate.Create(
            companyId ?? TestIds.CompanyId,
            name,
            membershipId ?? TestIds.MembershipId);
    }

    public static Product Product(
        Guid? id = null,
        Guid? companyId = null,
        Guid? orderId = null,
        Guid? variantId = null,
        Guid? productTemplateId = null,
        int quantity = 2,
        AuditInfo? auditInfo = null)
    {
        return global::Core.CPQ.ProductConfigurator.Domain.Products.Product.Restore(
            id ?? Guid.NewGuid(),
            companyId ?? TestIds.CompanyId,
            orderId ?? TestIds.OrderId,
            variantId ?? TestIds.VariantId,
            productTemplateId ?? Guid.NewGuid(),
            quantity,
            auditInfo ?? AuditInfo());
    }

    public static OrderVariant OrderVariant(
        Guid? companyId = null,
        Guid? orderId = null,
        bool isPriority = false)
    {
        return global::Core.CPQ.ProductConfigurator.Domain.Orders.Entities.OrderVariant.Create(
            companyId ?? TestIds.CompanyId,
            orderId ?? TestIds.OrderId,
            isPriority);
    }

    public static FieldValue FieldValue(
        Guid? companyId = null,
        FieldValueOwnerType ownerType = FieldValueOwnerType.Product,
        Guid? ownerId = null,
        Guid? fieldId = null,
        Guid? formId = null)
    {
        return global::Core.CPQ.ProductConfigurator.Domain.Fields.FieldValue.Create(
            companyId ?? TestIds.CompanyId,
            ownerType,
            ownerId ?? TestIds.ProductId,
            fieldId ?? TestIds.FieldId,
            formId);
    }

    public static FieldValue ProductFieldValue(
        Guid? productId = null,
        Guid? companyId = null,
        FieldValueOwnerType ownerType = FieldValueOwnerType.Product,
        string? value = "value")
    {
        var fieldValue = FieldValue(
            companyId,
            ownerType,
            productId,
            TestIds.FieldId);

        fieldValue.SetRawValues(value, null, null, null, null, null);

        return fieldValue;
    }
}
