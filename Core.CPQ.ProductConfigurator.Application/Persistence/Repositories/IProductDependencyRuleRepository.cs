using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IProductDependencyRuleRepository : IApplicationRepository<ProductDependencyRule>
{
    Task<List<ProductDependencyRule>> GetByTemplateId(Guid templateId, CancellationToken ct);
}
