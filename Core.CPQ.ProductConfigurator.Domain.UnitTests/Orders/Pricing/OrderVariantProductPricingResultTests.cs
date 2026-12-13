using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders.Pricing;

public class OrderVariantProductPricingResultTests
{
    [Fact]
    public void Constructor_WithValues_CreatesResult()
    {
        var product = DomainTestData.Product();
        var template = DomainTestData.ProductTemplate(id: product.ProductTemplateId);
        var fieldValue = DomainTestData.ProductFieldValue(product.Id);
        var price = PricingCalculationResult.Success(10, 20);

        var result = new OrderVariantProductPricingResult(
            product,
            template,
            [fieldValue],
            price);

        Assert.Same(product, result.Product);
        Assert.Same(template, result.Template);
        Assert.Equal([fieldValue], result.FieldValues);
        Assert.Same(price, result.Price);
    }

    [Fact]
    public void RecordEquality_WithSameValues_ReturnsEqual()
    {
        var product = DomainTestData.Product();
        var template = DomainTestData.ProductTemplate(id: product.ProductTemplateId);
        var fieldValues = new[] { DomainTestData.ProductFieldValue(product.Id) };
        var price = PricingCalculationResult.Success(10, 20);
        var first = new OrderVariantProductPricingResult(product, template, fieldValues, price);
        var second = new OrderVariantProductPricingResult(product, template, fieldValues, price);

        Assert.Equal(first, second);
    }
}
