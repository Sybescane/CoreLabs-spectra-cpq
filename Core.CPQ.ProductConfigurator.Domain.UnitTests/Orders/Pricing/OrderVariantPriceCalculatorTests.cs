using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders.Pricing;

public class OrderVariantPriceCalculatorTests
{
    private readonly OrderVariantPriceCalculator _calculator = new(
        new ProductPriceCalculator([new SimplePricingStrategy()]),
        new ProductPricingContextFactory());

    [Fact]
    public void Calculate_WithValidProducts_ReturnsProductResultsAndTotalAmount()
    {
        var variant = DomainTestData.OrderVariant(isPriority: true);
        var firstTemplate = CreateTemplate(basePrice: 10);
        var secondTemplate = CreateTemplate(basePrice: 25);
        var firstProduct = DomainTestData.Product(
            id: Guid.NewGuid(),
            variantId: variant.Id,
            productTemplateId: firstTemplate.Id,
            quantity: 3);
        var secondProduct = DomainTestData.Product(
            id: Guid.NewGuid(),
            variantId: variant.Id,
            productTemplateId: secondTemplate.Id,
            quantity: 2);

        var result = _calculator.Calculate(
            variant,
            [firstProduct, secondProduct],
            [firstTemplate, secondTemplate],
            []);

        Assert.Equal(variant.Id, result.VariantId);
        Assert.True(result.IsPriority);
        Assert.Equal(80, result.TotalAmount);
        Assert.Equal(2, result.Products.Count);
        Assert.Contains(result.Products, x => x.Product == firstProduct && x.Template == firstTemplate);
        Assert.Contains(result.Products, x => x.Product == secondProduct && x.Template == secondTemplate);
    }

    [Theory]
    [InlineData("variant")]
    [InlineData("products")]
    [InlineData("templates")]
    [InlineData("fieldValues")]
    public void Calculate_WithNullArgument_ThrowsArgumentNullException(string nullArgument)
    {
        var variant = DomainTestData.OrderVariant();
        var template = CreateTemplate();
        var product = DomainTestData.Product(
            variantId: variant.Id,
            productTemplateId: template.Id);

        var ex = Assert.Throws<ArgumentNullException>(() =>
            _calculator.Calculate(
                nullArgument == "variant" ? null! : variant,
                nullArgument == "products" ? null! : [product],
                nullArgument == "templates" ? null! : [template],
                nullArgument == "fieldValues" ? null! : []));

        Assert.Equal(nullArgument, ex.ParamName);
    }

    [Fact]
    public void Calculate_WithProductFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var template = CreateTemplate(companyId: TestIds.AnotherCompanyId);
        var product = DomainTestData.Product(
            companyId: TestIds.AnotherCompanyId,
            orderId: variant.OrderId,
            variantId: variant.Id,
            productTemplateId: template.Id);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _calculator.Calculate(variant, [product], [template], []));

        Assert.Equal("Product belongs to another company", ex.Message);
    }

    [Fact]
    public void Calculate_WithProductFromAnotherOrder_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var template = CreateTemplate();
        var product = DomainTestData.Product(
            orderId: Guid.NewGuid(),
            variantId: variant.Id,
            productTemplateId: template.Id);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _calculator.Calculate(variant, [product], [template], []));

        Assert.Equal("Product belongs to another order", ex.Message);
    }

    [Fact]
    public void Calculate_WithProductFromAnotherVariant_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var template = CreateTemplate();
        var product = DomainTestData.Product(productTemplateId: template.Id);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _calculator.Calculate(variant, [product], [template], []));

        Assert.Equal("Product belongs to another variant", ex.Message);
    }

    [Fact]
    public void Calculate_WithMissingTemplate_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var product = DomainTestData.Product(variantId: variant.Id);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _calculator.Calculate(variant, [product], [], []));

        Assert.Equal($"Product template {product.ProductTemplateId} not found", ex.Message);
    }

    [Fact]
    public void Calculate_WithFieldValueFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var (variant, product, template) = CreateVariantProductAndTemplate();
        var fieldValue = FieldValue.Create(
            TestIds.AnotherCompanyId,
            FieldValueOwnerType.Product,
            product.Id,
            TestIds.FieldId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _calculator.Calculate(variant, [product], [template], [fieldValue]));

        Assert.Equal("Field value belongs to another company", ex.Message);
    }

    [Fact]
    public void Calculate_WithFieldValueForAnotherOwnerType_ThrowsInvalidOperationException()
    {
        var (variant, product, template) = CreateVariantProductAndTemplate();
        var fieldValue = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Order,
            product.Id,
            TestIds.FieldId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _calculator.Calculate(variant, [product], [template], [fieldValue]));

        Assert.Equal("Field value does not belong to product", ex.Message);
    }

    [Fact]
    public void Calculate_WithFieldValueForAnotherProduct_ThrowsInvalidOperationException()
    {
        var (variant, product, template) = CreateVariantProductAndTemplate();
        var fieldValue = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Product,
            Guid.NewGuid(),
            TestIds.FieldId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            _calculator.Calculate(variant, [product], [template], [fieldValue]));

        Assert.Equal("Field value belongs to another product", ex.Message);
    }

    private static (OrderVariant Variant, Product Product, ProductTemplate Template) CreateVariantProductAndTemplate()
    {
        var variant = DomainTestData.OrderVariant();
        var template = CreateTemplate();
        var product = DomainTestData.Product(
            id: TestIds.ProductId,
            variantId: variant.Id,
            productTemplateId: template.Id);

        return (variant, product, template);
    }

    private static ProductTemplate CreateTemplate(
        double basePrice = 10,
        Guid? companyId = null)
    {
        return DomainTestData.ProductTemplate(
            id: Guid.NewGuid(),
            companyId: companyId,
            pricing: new ProductPricing(basePrice, null, PricingMode.Simple));
    }
}
