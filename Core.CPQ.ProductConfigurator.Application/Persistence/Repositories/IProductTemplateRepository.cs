using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IProductTemplateRepository : IApplicationRepository<ProductTemplate>
{
    Task<ProductTemplate?> GetDomainByIdAsync(Guid id, CancellationToken ct = default);

    Task UpdateAsync(ProductTemplate template, CancellationToken ct = default);

    Task UpdatePricingAsync(Guid templateId, ProductPricing pricing, CancellationToken ct = default);

    Task<ProductTemplate?> GetFull(Guid id, CancellationToken ct);

    Task AddFieldAsync(
        Guid templateId,
        FieldDefinition field,
        CancellationToken ct = default);

    void UpdateField(Guid templateId, FieldDefinition field);

    Task DeleteFieldAsync(
        Guid templateId,
        Guid fieldId,
        CancellationToken ct = default);

    Task<List<ProductTemplate>> GetByIdsAsync(Guid[] ids, CancellationToken ct);
    
    Task<List<string>> GetNamesByPrefix(
        Guid companyId,
        Guid categoryId,
        string prefix,
        CancellationToken ct);
}
