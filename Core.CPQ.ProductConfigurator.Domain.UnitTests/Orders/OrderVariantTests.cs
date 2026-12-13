using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Orders;

public class OrderVariantTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<OrderVariant>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesVariant()
    {
        var variant = OrderVariant.Create(TestIds.CompanyId, TestIds.OrderId, isPriority: true);

        Assert.NotEqual(Guid.Empty, variant.Id);
        Assert.Equal(TestIds.CompanyId, variant.CompanyId);
        Assert.Equal(TestIds.OrderId, variant.OrderId);
        Assert.True(variant.IsPriority);
    }

    [Theory]
    [MemberData(nameof(InvalidRestoreArguments))]
    public void Restore_WithInvalidArguments_ThrowsArgumentException(
        Guid id,
        Guid companyId,
        Guid orderId,
        string expectedParamName)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            OrderVariant.Restore(id, companyId, orderId, isPriority: false));

        Assert.Equal(expectedParamName, ex.ParamName);
    }

    public static TheoryData<Guid, Guid, Guid, string> InvalidRestoreArguments()
    {
        return new TheoryData<Guid, Guid, Guid, string>
        {
            { Guid.Empty, TestIds.CompanyId, TestIds.OrderId, "id" },
            { Guid.NewGuid(), Guid.Empty, TestIds.OrderId, "companyId" },
            { Guid.NewGuid(), TestIds.CompanyId, Guid.Empty, "orderId" }
        };
    }

    [Fact]
    public void Restore_WithValidValues_RestoresVariant()
    {
        var id = Guid.NewGuid();

        var variant = OrderVariant.Restore(id, TestIds.CompanyId, TestIds.OrderId, isPriority: true);

        Assert.Equal(id, variant.Id);
        Assert.True(variant.IsPriority);
    }

    [Fact]
    public void Copy_CreatesNonPriorityCopy()
    {
        var variant = DomainTestData.OrderVariant(isPriority: true);

        var copy = variant.Copy();

        Assert.NotEqual(variant.Id, copy.Id);
        Assert.Equal(variant.CompanyId, copy.CompanyId);
        Assert.Equal(variant.OrderId, copy.OrderId);
        Assert.False(copy.IsPriority);
    }

    [Fact]
    public void CopyWithProducts_CopiesVariantProductsAndFieldValues()
    {
        var variant = DomainTestData.OrderVariant();
        var product = DomainTestData.Product(variantId: variant.Id);
        var fieldValue = DomainTestData.ProductFieldValue(product.Id);

        var copy = variant.CopyWithProducts([product], [fieldValue], TestIds.MembershipId);

        Assert.NotEqual(variant.Id, copy.Variant.Id);
        Assert.Equal(variant.CompanyId, copy.Variant.CompanyId);
        Assert.Equal(variant.OrderId, copy.Variant.OrderId);
        Assert.False(copy.Variant.IsPriority);

        var copiedProduct = Assert.Single(copy.Products);
        Assert.NotEqual(product.Id, copiedProduct.Id);
        Assert.Equal(copy.Variant.Id, copiedProduct.VariantId);
        Assert.Equal(product.ProductTemplateId, copiedProduct.ProductTemplateId);
        Assert.Equal(product.Quantity, copiedProduct.Quantity);

        var copiedFieldValue = Assert.Single(copy.FieldValues);
        Assert.NotEqual(fieldValue.Id, copiedFieldValue.Id);
        Assert.Equal(copiedProduct.Id, copiedFieldValue.OwnerId);
        Assert.Equal(fieldValue.FieldId, copiedFieldValue.FieldId);
        Assert.Equal(fieldValue.ValueString, copiedFieldValue.ValueString);
    }

    [Fact]
    public void CopyWithProducts_WithNullProducts_ThrowsArgumentNullException()
    {
        var variant = DomainTestData.OrderVariant();

        var ex = Assert.Throws<ArgumentNullException>(() =>
            variant.CopyWithProducts(null!, [], TestIds.MembershipId));

        Assert.Equal("products", ex.ParamName);
    }

    [Fact]
    public void CopyWithProducts_WithNullFieldValues_ThrowsArgumentNullException()
    {
        var variant = DomainTestData.OrderVariant();

        var ex = Assert.Throws<ArgumentNullException>(() =>
            variant.CopyWithProducts([], null!, TestIds.MembershipId));

        Assert.Equal("fieldValues", ex.ParamName);
    }

    [Fact]
    public void CopyWithProducts_WithEmptyUserId_ThrowsArgumentException()
    {
        var variant = DomainTestData.OrderVariant();

        var ex = Assert.Throws<ArgumentException>(() =>
            variant.CopyWithProducts([], [], Guid.Empty));

        Assert.Equal("membershipId", ex.ParamName);
    }

    [Fact]
    public void CopyWithProducts_WithProductFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var product = DomainTestData.Product(variantId: variant.Id, companyId: TestIds.AnotherCompanyId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            variant.CopyWithProducts([product], [], TestIds.MembershipId));

        Assert.Equal("Product belongs to another company", ex.Message);
    }

    [Fact]
    public void CopyWithProducts_WithProductFromAnotherOrder_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var product = DomainTestData.Product(variantId: variant.Id, orderId: Guid.NewGuid());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            variant.CopyWithProducts([product], [], TestIds.MembershipId));

        Assert.Equal("Product belongs to another order", ex.Message);
    }

    [Fact]
    public void CopyWithProducts_WithProductFromAnotherVariant_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var product = DomainTestData.Product(variantId: Guid.NewGuid());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            variant.CopyWithProducts([product], [], TestIds.MembershipId));

        Assert.Equal("Product belongs to another variant", ex.Message);
    }

    [Fact]
    public void CopyWithProducts_WithFieldValueFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var product = DomainTestData.Product(variantId: variant.Id);
        var fieldValue = DomainTestData.ProductFieldValue(product.Id, companyId: TestIds.AnotherCompanyId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            variant.CopyWithProducts([product], [fieldValue], TestIds.MembershipId));

        Assert.Equal("Field value belongs to another company", ex.Message);
    }

    [Fact]
    public void CopyWithProducts_WithFieldValueNotOwnedByProduct_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var product = DomainTestData.Product(variantId: variant.Id);
        var fieldValue = DomainTestData.ProductFieldValue(product.Id, ownerType: FieldValueOwnerType.Order);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            variant.CopyWithProducts([product], [fieldValue], TestIds.MembershipId));

        Assert.Equal("Field value does not belong to product", ex.Message);
    }

    [Fact]
    public void CopyWithProducts_WithFieldValueFromAnotherProduct_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();
        var product = DomainTestData.Product(variantId: variant.Id);
        var fieldValue = DomainTestData.ProductFieldValue(Guid.NewGuid());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            variant.CopyWithProducts([product], [fieldValue], TestIds.MembershipId));

        Assert.Equal("Field value belongs to another product", ex.Message);
    }

    [Fact]
    public void SetPriority_SetsPriority()
    {
        var variant = DomainTestData.OrderVariant(isPriority: false);

        variant.SetPriority();

        Assert.True(variant.IsPriority);
    }

    [Fact]
    public void ResetPriority_ResetsPriority()
    {
        var variant = DomainTestData.OrderVariant(isPriority: true);

        variant.ResetPriority();

        Assert.False(variant.IsPriority);
    }

    [Fact]
    public void SetPriorityStatic_WithValidVariant_SetsOnlyTargetPriority()
    {
        var first = DomainTestData.OrderVariant(isPriority: true);
        var second = DomainTestData.OrderVariant(isPriority: false);

        var result = OrderVariant.SetPriority([first, second], second.Id);

        Assert.Same(second, result);
        Assert.False(first.IsPriority);
        Assert.True(second.IsPriority);
    }

    [Fact]
    public void SetPriorityStatic_WithNullVariants_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            OrderVariant.SetPriority(null!, Guid.NewGuid()));

        Assert.Equal("variants", ex.ParamName);
    }

    [Fact]
    public void SetPriorityStatic_WithEmptyPriorityVariantId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            OrderVariant.SetPriority([], Guid.Empty));

        Assert.Equal("priorityVariantId", ex.ParamName);
    }

    [Fact]
    public void SetPriorityStatic_WithUnknownPriorityVariantId_ThrowsInvalidOperationException()
    {
        var variant = DomainTestData.OrderVariant();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            OrderVariant.SetPriority([variant], Guid.NewGuid()));

        Assert.Equal("Priority variant was not found", ex.Message);
    }

    [Fact]
    public void SetPriorityStatic_WithVariantsFromDifferentCompanies_ThrowsInvalidOperationException()
    {
        var first = DomainTestData.OrderVariant();
        var second = DomainTestData.OrderVariant(companyId: TestIds.AnotherCompanyId);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            OrderVariant.SetPriority([first, second], first.Id));

        Assert.Equal("Variants belong to different companies", ex.Message);
    }

    [Fact]
    public void SetPriorityStatic_WithVariantsFromDifferentOrders_ThrowsInvalidOperationException()
    {
        var first = DomainTestData.OrderVariant();
        var second = DomainTestData.OrderVariant(orderId: Guid.NewGuid());

        var ex = Assert.Throws<InvalidOperationException>(() =>
            OrderVariant.SetPriority([first, second], first.Id));

        Assert.Equal("Variants belong to different orders", ex.Message);
    }

}
