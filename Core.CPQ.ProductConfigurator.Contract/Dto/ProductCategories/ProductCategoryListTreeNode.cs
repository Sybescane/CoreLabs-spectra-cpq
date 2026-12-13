using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;

namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductCategories;

public class ProductCategoryTreeNode
{
    public required string Id { get; set; }
    public required string Name { get; set; } = null!;
    public List<ProductCategoryTreeNode> Children { get; set; } = [];
    public List<ProductTemplateShortResponse> Products { get; set; } = [];
}