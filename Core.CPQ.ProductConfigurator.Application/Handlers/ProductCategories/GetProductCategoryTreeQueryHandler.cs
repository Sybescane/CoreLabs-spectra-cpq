using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductCategories;
using Core.CPQ.ProductConfigurator.Contract.Queries.ProductCategories;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.ProductCategories;

internal sealed class GetProductCategoryTreeQueryHandler(
    IProductCategoryRepository categoryRepository,
    IProductTemplateService productTemplateService)
    : IQueryHandler<GetProductCategoryTreeQuery, List<ProductCategoryTreeNode>>
{
    // TODO: переписать на SQL возвращающий дерево категорий с продуктами, чтобы не тянуть все продукты в память
    public async Task<List<ProductCategoryTreeNode>> Handle(
        GetProductCategoryTreeQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;

        var categories = await categoryRepository.GetByCompanyAsync(companyId, ct);
        var productTemplates = await productTemplateService.GetTemplatesAsync(query.Company, ct);

        var productLookup = productTemplates
            .GroupBy(p => p.CategoryId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var nodes = categories.ToDictionary(
            c => c.Id.ToString(),
            c => new ProductCategoryTreeNode
            {
                Id = c.Id.ToString(),
                Name = c.Name,
                Products = productLookup.TryGetValue(c.Id, out var list) ? list : []
            });

        List<ProductCategoryTreeNode> roots = [];
        foreach (var category in categories)
        {
            if (category.ParentCategoryId is null)
            {
                roots.Add(nodes[category.Id.ToString()]);
            }
            else if (nodes.TryGetValue(category.ParentCategoryId.Value.ToString(), out var parent))
            {
                parent.Children.Add(nodes[category.Id.ToString()]);
            }
        }

        return roots;
    }
}
