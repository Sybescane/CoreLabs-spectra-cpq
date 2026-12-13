using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products.Pricing;

public class ProductPricingContextFactoryTests
{
    private readonly ProductPricingContextFactory _factory = new();

    [Fact]
    public void Create_WithTemplateProductAndFieldValues_CreatesPricingContext()
    {
        var templateId = Guid.NewGuid();
        var field = DomainTestData.FieldDefinition(key: "Width");
        var templateField = FieldDefinition.Create(
            field.Key,
            field.Name,
            field.Description,
            isRequired: true,
            config: field.Config,
            order: 0);
        var pricing = new ProductPricing(100, "width * quantity", PricingMode.Formula);
        var template = DomainTestData.ProductTemplate(
            id: templateId,
            pricing: pricing,
            fields: [templateField]);
        var product = DomainTestData.Product(
            id: TestIds.ProductId,
            productTemplateId: template.Id,
            quantity: 3);
        var fieldValue = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Product,
            product.Id,
            templateField.Id);
        fieldValue.SetValue(12);

        var context = _factory.Create(template, product, [fieldValue]);

        Assert.Same(pricing, context.Pricing);
        Assert.Equal(3, context.Quantity);
        Assert.True(context.Variables.TryGet("width", out var width));
        Assert.Equal(12d, width);
    }

    [Fact]
    public void Create_IgnoresValuesWithoutTemplateField()
    {
        var template = DomainTestData.ProductTemplate(id: Guid.NewGuid());
        var product = DomainTestData.Product(
            productTemplateId: template.Id,
            quantity: 2);
        var fieldValue = DomainTestData.ProductFieldValue(productId: product.Id);

        var context = _factory.Create(template, product, [fieldValue]);

        Assert.Empty(context.Variables.Values);
    }

    [Theory]
    [InlineData("template")]
    [InlineData("product")]
    [InlineData("fieldValues")]
    public void Create_WithNullArgument_ThrowsArgumentNullException(string nullArgument)
    {
        var template = DomainTestData.ProductTemplate(id: Guid.NewGuid());
        var product = DomainTestData.Product(productTemplateId: template.Id);
        IReadOnlyCollection<FieldValue> fieldValues = [];

        var ex = Assert.Throws<ArgumentNullException>(() =>
            _factory.Create(
                nullArgument == "template" ? null! : template,
                nullArgument == "product" ? null! : product,
                nullArgument == "fieldValues" ? null! : fieldValues));

        Assert.Equal(nullArgument, ex.ParamName);
    }

    [Fact]
    public void Create_WithProductFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.ProductTemplate(id: Guid.NewGuid());
        var product = DomainTestData.Product(
            companyId: TestIds.AnotherCompanyId,
            productTemplateId: template.Id);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _factory.Create(template, product, []));

        Assert.Equal("Product and template belong to different companies", ex.Message);
    }

    [Fact]
    public void Create_WithProductUsingAnotherTemplate_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.ProductTemplate(id: Guid.NewGuid());
        var product = DomainTestData.Product(productTemplateId: Guid.NewGuid());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _factory.Create(template, product, []));

        Assert.Equal("Product uses another template", ex.Message);
    }

    [Fact]
    public void Create_WithFieldValueFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var (template, product, fieldValue) = CreateTemplateProductAndValue();
        fieldValue = FieldValue.Create(
            TestIds.AnotherCompanyId,
            FieldValueOwnerType.Product,
            product.Id,
            fieldValue.FieldId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _factory.Create(template, product, [fieldValue]));

        Assert.Equal("Field value belongs to another company", ex.Message);
    }

    [Fact]
    public void Create_WithFieldValueForAnotherOwnerType_ThrowsInvalidOperationException()
    {
        var (template, product, fieldValue) = CreateTemplateProductAndValue();
        fieldValue = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Order,
            product.Id,
            fieldValue.FieldId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _factory.Create(template, product, [fieldValue]));

        Assert.Equal("Field value does not belong to product", ex.Message);
    }

    [Fact]
    public void Create_WithFieldValueForAnotherProduct_ThrowsInvalidOperationException()
    {
        var (template, product, fieldValue) = CreateTemplateProductAndValue();
        fieldValue = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Product,
            Guid.NewGuid(),
            fieldValue.FieldId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _factory.Create(template, product, [fieldValue]));

        Assert.Equal("Field value belongs to another product", ex.Message);
    }

    private static (ProductTemplate Template, Product Product, FieldValue FieldValue) CreateTemplateProductAndValue()
    {
        var templateId = Guid.NewGuid();
        var field = DomainTestData.FieldDefinition(key: "width");
        var templateField = FieldDefinition.Create(
            field.Key,
            field.Name,
            field.Description,
            isRequired: false,
            config: field.Config,
            order: 0);
        var template = DomainTestData.ProductTemplate(
            id: templateId,
            fields:
            [
                templateField
            ]);
        var product = DomainTestData.Product(
            id: TestIds.ProductId,
            productTemplateId: template.Id);
        var fieldValue = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Product,
            product.Id,
            templateField.Id);

        return (template, product, fieldValue);
    }
}
