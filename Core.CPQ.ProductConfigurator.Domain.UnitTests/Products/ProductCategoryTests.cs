using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products;

public class ProductCategoryTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<ProductCategory>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesCategory()
    {
        var parentId = Guid.NewGuid();

        var category = ProductCategory.Create(TestIds.CompanyId, "  Doors  ", parentId);

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal(TestIds.CompanyId, category.CompanyId);
        Assert.Equal("Doors", category.Name);
        Assert.Equal(parentId, category.ParentCategoryId);
    }

    [Fact]
    public void Constructor_WithEmptyId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new ProductCategory(Guid.Empty, TestIds.CompanyId, "Doors"));

        Assert.Equal("id", ex.ParamName);
    }

    [Fact]
    public void Constructor_WithEmptyCompanyId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            ProductCategory.Create(Guid.Empty, "Doors"));

        Assert.Equal("companyId", ex.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_ThrowsArgumentException(string? name)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            ProductCategory.Create(TestIds.CompanyId, name!));

        Assert.Equal("name", ex.ParamName);
    }

    [Fact]
    public void Rename_WithValidName_TrimsAndUpdatesName()
    {
        var category = DomainTestData.ProductCategory();

        category.Rename("  Windows  ");

        Assert.Equal("Windows", category.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithBlankName_ThrowsArgumentException(string? name)
    {
        var category = DomainTestData.ProductCategory();

        var ex = Assert.Throws<ArgumentException>(() =>
            category.Rename(name!));

        Assert.Equal("name", ex.ParamName);
    }

    [Fact]
    public void MoveToParent_WithAnotherCategoryId_UpdatesParent()
    {
        var category = DomainTestData.ProductCategory();
        var parentId = Guid.NewGuid();

        category.MoveToParent(parentId);

        Assert.Equal(parentId, category.ParentCategoryId);
    }

    [Fact]
    public void MoveToParent_WithOwnId_ThrowsInvalidOperationException()
    {
        var category = DomainTestData.ProductCategory();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            category.MoveToParent(category.Id));

        Assert.Equal("Category cannot be parent of itself", ex.Message);
    }

    [Fact]
    public void MakeRoot_ClearsParent()
    {
        var category = DomainTestData.ProductCategory(parentCategoryId: Guid.NewGuid());

        category.MakeRoot();

        Assert.Null(category.ParentCategoryId);
    }
}
