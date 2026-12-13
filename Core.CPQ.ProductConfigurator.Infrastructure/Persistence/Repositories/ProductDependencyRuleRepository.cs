using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class ProductDependencyRuleRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<ProductDependencyRuleEntity, ProductDependencyRule>(context), IProductDependencyRuleRepository
{
    public async Task<List<ProductDependencyRule>> GetByTemplateId(Guid templateId, CancellationToken ct)
    {
        var entities = await Set
            .Where(x => x.ProductTemplateId == templateId)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    protected override ProductDependencyRule ToModel(ProductDependencyRuleEntity entity) => entity.ToModel();

    protected override ProductDependencyRuleEntity ToEntity(ProductDependencyRule model) => model.ToEntity();
}
