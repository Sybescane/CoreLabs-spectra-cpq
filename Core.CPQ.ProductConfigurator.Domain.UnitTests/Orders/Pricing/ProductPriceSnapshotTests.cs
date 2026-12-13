using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders.Pricing;

public class ProductPriceSnapshotTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<ProductPriceSnapshot>();
        MaterializerAssert.CanCreate<ProductPriceSnapshotPackagingItem>();
    }

    [Fact]
    public void CreateFromCalculation_WithSuccessfulCalculation_CreatesActiveSnapshot()
    {
        var product = DomainTestData.Product(quantity: 3);
        var template = CreateTemplate(product.ProductTemplateId);
        var calculation = PricingCalculationResult.Success(100, 300);

        var snapshot = ProductPriceSnapshot.CreateFromCalculation(
            product,
            template,
            calculation,
            TestIds.MembershipId);

        Assert.NotEqual(Guid.Empty, snapshot.Id);
        Assert.Equal(product.Id, snapshot.ProductId);
        Assert.Equal(template.Id, snapshot.ProductTemplateId);
        Assert.Equal(template.Version, snapshot.ProductTemplateVersion);
        Assert.Equal(product.Quantity, snapshot.Quantity);
        Assert.Equal("RUB", snapshot.Currency);
        Assert.Equal(ProductPriceSourceType.CatalogFixedPrice, snapshot.CalculatedSourceType);
        Assert.Equal(ProductPriceSourceType.CatalogFixedPrice, snapshot.SelectedSourceType);
        Assert.Equal(100, snapshot.CalculatedUnitPrice);
        Assert.Equal(300, snapshot.CalculatedTotalPrice);
        Assert.Equal(100, snapshot.FinalUnitPrice);
        Assert.Equal(300, snapshot.FinalTotalPrice);
        Assert.Equal(ProductPriceSnapshotStatus.Active, snapshot.Status);
        Assert.False(snapshot.IsManualOverride);
    }

    [Fact]
    public void CreateFromCalculation_WithFailedCalculation_ThrowsInvalidOperationException()
    {
        var product = DomainTestData.Product();
        var template = CreateTemplate(product.ProductTemplateId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            ProductPriceSnapshot.CreateFromCalculation(
                product,
                template,
                PricingCalculationResult.Fail("failed"),
                TestIds.MembershipId));

        Assert.Equal("Cannot create price snapshot from failed calculation", ex.Message);
    }

    [Fact]
    public void CreateManual_CreatesManualOverrideSnapshot()
    {
        var product = DomainTestData.Product(quantity: 2);
        var template = CreateTemplate(product.ProductTemplateId);

        var snapshot = ProductPriceSnapshot.CreateManual(
            product,
            template,
            unitPrice: 90,
            TestIds.MembershipId,
            reason: "Discount");

        Assert.True(snapshot.IsManualOverride);
        Assert.Equal(ProductPriceSourceType.ManualOverride, snapshot.CalculatedSourceType);
        Assert.Equal(ProductPriceSourceType.ManualOverride, snapshot.SelectedSourceType);
        Assert.Null(snapshot.CalculatedUnitPrice);
        Assert.Null(snapshot.CalculatedTotalPrice);
        Assert.Equal(90, snapshot.FinalUnitPrice);
        Assert.Equal(180, snapshot.FinalTotalPrice);
        Assert.Equal("Discount", snapshot.OverrideReason);
    }

    [Fact]
    public void OverrideFinalPrice_ChangesFinalPriceWithoutChangingCalculatedPrice()
    {
        var product = DomainTestData.Product(quantity: 2);
        var template = CreateTemplate(product.ProductTemplateId);
        var snapshot = ProductPriceSnapshot.CreateFromCalculation(
            product,
            template,
            PricingCalculationResult.Success(100, 200),
            TestIds.MembershipId);

        snapshot.OverrideFinalPrice(80, TestIds.MembershipId, "Manager discount");

        Assert.Equal(100, snapshot.CalculatedUnitPrice);
        Assert.Equal(200, snapshot.CalculatedTotalPrice);
        Assert.Equal(80, snapshot.FinalUnitPrice);
        Assert.Equal(160, snapshot.FinalTotalPrice);
        Assert.Equal(ProductPriceSourceType.ManualOverride, snapshot.SelectedSourceType);
        Assert.True(snapshot.IsManualOverride);
        Assert.Equal("Manager discount", snapshot.OverrideReason);
    }

    [Fact]
    public void MarkStale_ChangesStatus()
    {
        var snapshot = CreateSnapshot();

        snapshot.MarkStale(TestIds.MembershipId);

        Assert.Equal(ProductPriceSnapshotStatus.Stale, snapshot.Status);
    }

    [Fact]
    public void Supersede_ChangesStatusAndSetsAuditData()
    {
        var snapshot = CreateSnapshot();

        snapshot.Supersede(TestIds.MembershipId);

        Assert.Equal(ProductPriceSnapshotStatus.Superseded, snapshot.Status);
        Assert.NotNull(snapshot.SupersededAt);
        Assert.Equal(TestIds.MembershipId, snapshot.SupersededBy);
    }

    [Fact]
    public void OverrideFinalPrice_ForSupersededSnapshot_ThrowsInvalidOperationException()
    {
        var snapshot = CreateSnapshot();
        snapshot.Supersede(TestIds.MembershipId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            snapshot.OverrideFinalPrice(80, TestIds.MembershipId));

        Assert.Equal("Superseded price snapshot cannot be changed", ex.Message);
    }

    private static ProductPriceSnapshot CreateSnapshot()
    {
        var product = DomainTestData.Product(quantity: 2);
        var template = CreateTemplate(product.ProductTemplateId);

        return ProductPriceSnapshot.CreateFromCalculation(
            product,
            template,
            PricingCalculationResult.Success(100, 200),
            TestIds.MembershipId);
    }

    private static ProductTemplate CreateTemplate(Guid templateId)
    {
        return DomainTestData.ProductTemplate(
            id: templateId,
            pricing: new ProductPricing(
                basePrice: 100,
                unitPriceFormula: null,
                pricingMode: PricingMode.Simple));
    }
}
