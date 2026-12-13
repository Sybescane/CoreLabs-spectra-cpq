using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products;

public class ProductTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<Product>();
    }

    [Fact]
    public void Constructor_WithValidValues_CreatesProduct()
    {
        var id = Guid.NewGuid();
        var templateId = Guid.NewGuid();
        var auditInfo = AuditInfo.Create(TestIds.MembershipId);

        var product = new Product(
            id,
            TestIds.CompanyId,
            TestIds.OrderId,
            TestIds.VariantId,
            templateId,
            quantity: 2,
            auditInfo);

        Assert.Equal(id, product.Id);
        Assert.Equal(TestIds.CompanyId, product.CompanyId);
        Assert.Equal(TestIds.OrderId, product.OrderId);
        Assert.Equal(TestIds.VariantId, product.VariantId);
        Assert.Equal(templateId, product.ProductTemplateId);
        Assert.Equal(2, product.Quantity);
        Assert.Same(auditInfo, product.AuditInfo);
    }

    [Theory]
    [MemberData(nameof(InvalidConstructorArguments))]
    public void Constructor_WithInvalidArguments_ThrowsArgumentException(
        Guid id,
        Guid companyId,
        Guid orderId,
        Guid variantId,
        Guid productTemplateId,
        int quantity,
        string expectedParamName)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new Product(
                id,
                companyId,
                orderId,
                variantId,
                productTemplateId,
                quantity,
                AuditInfo.Create(TestIds.MembershipId)));

        Assert.Equal(expectedParamName, ex.ParamName);
    }

    public static TheoryData<Guid, Guid, Guid, Guid, Guid, int, string> InvalidConstructorArguments()
    {
        var productId = Guid.NewGuid();
        var templateId = Guid.NewGuid();

        return new TheoryData<Guid, Guid, Guid, Guid, Guid, int, string>
        {
            { Guid.Empty, TestIds.CompanyId, TestIds.OrderId, TestIds.VariantId, templateId, 1, "id" },
            { productId, Guid.Empty, TestIds.OrderId, TestIds.VariantId, templateId, 1, "companyId" },
            { productId, TestIds.CompanyId, Guid.Empty, TestIds.VariantId, templateId, 1, "orderId" },
            { productId, TestIds.CompanyId, TestIds.OrderId, Guid.Empty, templateId, 1, "variantId" },
            { productId, TestIds.CompanyId, TestIds.OrderId, TestIds.VariantId, Guid.Empty, 1, "productTemplateId" },
            { productId, TestIds.CompanyId, TestIds.OrderId, TestIds.VariantId, templateId, 0, "quantity" },
            { productId, TestIds.CompanyId, TestIds.OrderId, TestIds.VariantId, templateId, -1, "quantity" }
        };
    }

    [Fact]
    public void Constructor_WithNullAuditInfo_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            new Product(
                Guid.NewGuid(),
                TestIds.CompanyId,
                TestIds.OrderId,
                TestIds.VariantId,
                Guid.NewGuid(),
                quantity: 1,
                auditInfo: null!));

        Assert.Equal("auditInfo", ex.ParamName);
    }

    [Fact]
    public void Create_WithProductTemplate_CreatesProduct()
    {
        var template = DomainTestData.ProductTemplate();

        var product = Product.Create(
            TestIds.CompanyId,
            TestIds.OrderId,
            TestIds.VariantId,
            template,
            quantity: 3,
            TestIds.MembershipId);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal(TestIds.CompanyId, product.CompanyId);
        Assert.Equal(TestIds.OrderId, product.OrderId);
        Assert.Equal(TestIds.VariantId, product.VariantId);
        Assert.Equal(template.Id, product.ProductTemplateId);
        Assert.Equal(3, product.Quantity);
        Assert.Equal(TestIds.MembershipId, product.AuditInfo.CreatedBy);
    }

    [Fact]
    public void Create_WithNullProductTemplate_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            Product.Create(
                TestIds.CompanyId,
                TestIds.OrderId,
                TestIds.VariantId,
                productTemplate: null!,
                quantity: 1,
                TestIds.MembershipId));

        Assert.Equal("productTemplate", ex.ParamName);
    }

    [Fact]
    public void Create_WithProductTemplateFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var template = DomainTestData.ProductTemplate(companyId: TestIds.AnotherCompanyId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            Product.Create(
                TestIds.CompanyId,
                TestIds.OrderId,
                TestIds.VariantId,
                template,
                quantity: 1,
                TestIds.MembershipId));

        Assert.Equal("Product template belongs to another company", ex.Message);
    }

    [Fact]
    public void Create_WithProductTemplateId_CreatesProduct()
    {
        var templateId = Guid.NewGuid();

        var product = Product.Create(
            TestIds.CompanyId,
            TestIds.OrderId,
            TestIds.VariantId,
            templateId,
            quantity: 1,
            TestIds.MembershipId);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal(templateId, product.ProductTemplateId);
        Assert.Equal(TestIds.MembershipId, product.AuditInfo.CreatedBy);
    }

    [Fact]
    public void Restore_CreatesProductWithSpecifiedIdAndAuditInfo()
    {
        var id = Guid.NewGuid();
        var auditInfo = AuditInfo.Restore(
            new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            TestIds.MembershipId,
            new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            TestIds.MembershipId);

        var product = Product.Restore(
            id,
            TestIds.CompanyId,
            TestIds.OrderId,
            TestIds.VariantId,
            Guid.NewGuid(),
            quantity: 1,
            auditInfo);

        Assert.Equal(id, product.Id);
        Assert.Same(auditInfo, product.AuditInfo);
    }

    [Fact]
    public void CopyToVariant_CreatesCopyForAnotherVariant()
    {
        var product = DomainTestData.Product();
        var variantId = Guid.NewGuid();

        var copy = product.CopyToVariant(variantId, TestIds.MembershipId);

        Assert.NotEqual(product.Id, copy.Id);
        Assert.Equal(product.CompanyId, copy.CompanyId);
        Assert.Equal(product.OrderId, copy.OrderId);
        Assert.Equal(variantId, copy.VariantId);
        Assert.Equal(product.ProductTemplateId, copy.ProductTemplateId);
        Assert.Equal(product.Quantity, copy.Quantity);
        Assert.Equal(TestIds.MembershipId, copy.AuditInfo.CreatedBy);
    }

    [Fact]
    public void ChangeQuantity_WithValidQuantity_UpdatesQuantity()
    {
        var product = DomainTestData.Product();

        product.ChangeQuantity(5);

        Assert.Equal(5, product.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ChangeQuantity_WithNonPositiveQuantity_ThrowsArgumentException(int quantity)
    {
        var product = DomainTestData.Product();

        var ex = Assert.Throws<ArgumentException>(() =>
            product.ChangeQuantity(quantity));

        Assert.Equal("quantity", ex.ParamName);
    }

    [Fact]
    public void Touch_UpdatesAuditInfo()
    {
        var product = DomainTestData.Product();
        var membershipId = Guid.NewGuid();

        product.Touch(membershipId);

        Assert.Equal(membershipId, product.AuditInfo.UpdatedBy);
    }

    [Fact]
    public void MoveToVariant_WithValidVariantId_UpdatesVariantId()
    {
        var product = DomainTestData.Product();
        var variantId = Guid.NewGuid();

        product.MoveToVariant(variantId);

        Assert.Equal(variantId, product.VariantId);
    }

    [Fact]
    public void MoveToVariant_WithEmptyVariantId_ThrowsArgumentException()
    {
        var product = DomainTestData.Product();

        var ex = Assert.Throws<ArgumentException>(() =>
            product.MoveToVariant(Guid.Empty));

        Assert.Equal("variantId", ex.ParamName);
    }

}
