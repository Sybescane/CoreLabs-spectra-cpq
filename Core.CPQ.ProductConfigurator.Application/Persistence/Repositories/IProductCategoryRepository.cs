using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IProductCategoryRepository : IApplicationRepository<ProductCategory>
{
    Task UpdateAsync(ProductCategory category, CancellationToken ct = default);

    Task<List<ProductCategory>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task<ProductCategory?> GetByIdAndCompanyAsync(Guid id, Guid companyId, CancellationToken ct = default);
    Task<ProductCategory?> GetDomainByIdAndCompanyAsync(Guid id, Guid companyId, CancellationToken ct = default);
    Task<bool> HasChildrenAsync(Guid parentId, CancellationToken ct = default);

    Task<bool> ExistsByNameInParentAsync(
        Guid companyId, Guid? parentCategoryId, string name, CancellationToken ct = default);
}
