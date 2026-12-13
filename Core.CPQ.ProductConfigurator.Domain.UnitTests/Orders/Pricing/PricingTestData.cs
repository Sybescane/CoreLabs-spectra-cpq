using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders.Pricing;

internal static class PricingTestData
{
    public static OrderVariantProductPricingResult ProductResult(double totalPrice)
    {
        var product = DomainTestData.Product();

        return new OrderVariantProductPricingResult(
            product,
            DomainTestData.ProductTemplate(id: product.ProductTemplateId),
            [DomainTestData.ProductFieldValue(product.Id)],
            PricingCalculationResult.Success(
                unitPrice: totalPrice / product.Quantity,
                totalPrice: totalPrice));
    }
}
