using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class ProductCategoryRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<ProductCategoryEntity, ProductCategory>(context), IProductCategoryRepository
{
    public override Task AddAsync(ProductCategory category, CancellationToken ct = default)
    {
        return Set.AddAsync(new ProductCategoryEntity
        {
            Id = category.Id,
            CompanyId = category.CompanyId,
            Name = category.Name,
            ParentCategoryId = category.ParentCategoryId
        }, ct).AsTask();
    }

    public async Task UpdateAsync(ProductCategory category, CancellationToken ct = default)
    {
        var entity = await Set.FirstOrDefaultAsync(x => x.Id == category.Id, ct)
            ?? throw new InvalidOperationException("Category not found");

        entity.Name = category.Name;
        entity.ParentCategoryId = category.ParentCategoryId;
    }

    public async Task<ProductCategory?> GetByIdAndCompanyAsync(Guid id, Guid companyId, CancellationToken ct = default)
    {
        var entity = await Set.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);
        return entity is null ? null : ToModel(entity);
    }

    public async Task<List<ProductCategory>> GetByCompanyAsync(
        Guid companyId,
        CancellationToken ct = default)
    {
        var entities = await Set
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public async Task<ProductCategory?> GetDomainByIdAndCompanyAsync(Guid id, Guid companyId, CancellationToken ct = default)
    {
        var entity = await GetByIdAndCompanyAsync(id, companyId, ct);

        return entity is null
            ? null
            : new ProductCategory(entity.Id, entity.CompanyId, entity.Name, entity.ParentCategoryId);
    }

    public Task<bool> HasChildrenAsync(Guid parentId, CancellationToken ct = default)
    {
        return Set.AnyAsync(x => x.ParentCategoryId == parentId, ct);
    }

    public Task<bool> ExistsByNameInParentAsync(
        Guid companyId, Guid? parentCategoryId, string name, CancellationToken ct = default)
    {
        return Set.AnyAsync(x =>
            x.CompanyId == companyId &&
            x.ParentCategoryId == parentCategoryId &&
            x.Name == name, ct);
    }

    protected override ProductCategory ToModel(ProductCategoryEntity entity) => entity.ToModel();

    protected override ProductCategoryEntity ToEntity(ProductCategory model) => model.ToEntity();
}
