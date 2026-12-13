using Core.CPQ.Framework.Common;

namespace Core.CPQ.ProductConfigurator.Domain.Products;

public class ProductCategory : DomainEntity
{
    private ProductCategory()
    {
    }

    public ProductCategory(
        Guid id,
        Guid companyId,
        string name,
        Guid? parentCategoryId = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Product category id is empty", nameof(id));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product category name is required", nameof(name));

        Id = id;
        CompanyId = companyId;
        Name = name.Trim();
        ParentCategoryId = parentCategoryId;
    }

    public Guid CompanyId { get; private set; }

    public string Name { get; private set; } = null!;

    public Guid? ParentCategoryId { get; private set; }

    public static ProductCategory Create(
        Guid companyId,
        string name,
        Guid? parentCategoryId = null)
    {
        return new ProductCategory(
            id: Guid.NewGuid(),
            companyId: companyId,
            name: name,
            parentCategoryId: parentCategoryId);
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product category name is required", nameof(name));

        Name = name.Trim();
    }

    public void MoveToParent(Guid? parentCategoryId)
    {
        if (parentCategoryId == Id)
            throw new InvalidOperationException("Category cannot be parent of itself");

        ParentCategoryId = parentCategoryId;
    }

    public void MakeRoot()
    {
        ParentCategoryId = null;
    }
}