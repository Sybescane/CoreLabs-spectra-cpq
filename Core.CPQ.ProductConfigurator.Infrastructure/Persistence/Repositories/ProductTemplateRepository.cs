using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class ProductTemplateRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<ProductTemplateEntity, ProductTemplate>(context), IProductTemplateRepository
{
    public override Task AddAsync(ProductTemplate template, CancellationToken ct = default)
    {
        return Set.AddAsync(template.ToEntityWithoutRelations(), ct).AsTask();
    }

    public async Task<ProductTemplate?> GetDomainByIdAsync(Guid id, CancellationToken ct = default)
    {
        var template = await Set
            .Include(x => x.Fields)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return template is null ? null : ToDomain(template);
    }

    public async Task UpdateAsync(ProductTemplate template, CancellationToken ct = default)
    {
        var entity = await Set
            .Include(x => x.Pricing.UnitOptions)
            .FirstOrDefaultAsync(x => x.Id == template.Id, ct)
            ?? throw new InvalidOperationException("Product template not found");

        entity.Name = template.Name;
        entity.CategoryId = template.CategoryId;
        entity.Version = template.Version;
        entity.Pricing = ToPersistence(template.Pricing);
    }

    public async Task UpdatePricingAsync(Guid templateId, ProductPricing pricing, CancellationToken ct = default)
    {
        var entity = await Set
            .Include(x => x.Pricing.UnitOptions)
            .FirstOrDefaultAsync(x => x.Id == templateId, ct)
            ?? throw new InvalidOperationException("Product template not found");

        entity.Pricing = ToPersistence(pricing);
    }

    public async Task<ProductTemplate?> GetFull(Guid id, CancellationToken ct)
    {
        var entity = await Set
            .AsNoTracking()
            .Include(x => x.Category)

            // поля
            .Include(x => x.Fields)

            // правила (source)
            .Include(x => x.DependencyRules)
            .ThenInclude(r => r.TargetProductTemplate)

            // правила (incoming)
            .Include(x => x.IncomingDependencyRules)
            .ThenInclude(r => r.ProductTemplate)

            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return entity is null ? null : ToModel(entity);
        
    }

    public Task AddFieldAsync(
        Guid templateId,
        FieldDefinition field,
        CancellationToken ct = default)
    {
        return Context.Set<ProductTemplateFieldEntity>()
            .AddAsync(field.ToProductTemplateFieldEntity(templateId), ct)
            .AsTask();
    }

    public void UpdateField(Guid templateId, FieldDefinition field)
    {
        Context.Set<ProductTemplateFieldEntity>().Update(field.ToProductTemplateFieldEntity(templateId));
    }

    public Task DeleteFieldAsync(
        Guid templateId,
        Guid fieldId,
        CancellationToken ct = default)
    {
        return Context.Set<ProductTemplateFieldEntity>()
            .Where(x => x.ProductTemplateId == templateId && x.Id == fieldId)
            .ExecuteDeleteAsync(ct);
    }

    public async Task<List<ProductTemplate>> GetByIdsAsync(Guid[] ids, CancellationToken ct)
    {
        var entities = await Set
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .Include(x => x.Fields)
            .Include(x => x.DependencyRules)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public Task<List<string>> GetNamesByPrefix(Guid companyId, Guid categoryId, string prefix, CancellationToken ct)
    {
        return Set
            .Where(x =>
                x.CompanyId == companyId &&
                x.CategoryId == categoryId &&
                EF.Functions.Like(x.Name, prefix + "%"))
            .Select(x => x.Name)
            .ToListAsync(ct);
        
    }

    protected override ProductTemplate ToModel(ProductTemplateEntity entity) => entity.ToModel();

    protected override ProductTemplateEntity ToEntity(ProductTemplate model) => model.ToEntity();

    private static ProductTemplate ToDomain(ProductTemplateEntity entity)
    {
        return new ProductTemplate(
            id: entity.Id,
            companyId: entity.CompanyId,
            categoryId: entity.CategoryId,
            name: entity.Name,
            version: entity.Version,
            pricing: ToDomain(entity.Pricing),
            fields: entity.Fields.Select(x => x.ToModel()),
            dependencyRules: []);
    }

    private static ProductPricing ToDomain(ProductPricingDefinitionEntity pricing)
    {
        return new ProductPricing(
            basePrice: pricing.BasePrice,
            unitPriceFormula: pricing.UnitPriceFormula,
            pricingMode: pricing.PricingMode,
            unitOptions: pricing.UnitOptions.Select(x => new ProductUnitOption(
                x.Id,
                x.UnitsPerPack,
                x.PackPrice)));
    }

    private static ProductPricingDefinitionEntity ToPersistence(ProductPricing pricing)
    {
        return new ProductPricingDefinitionEntity
        {
            BasePrice = pricing.BasePrice,
            UnitPriceFormula = pricing.UnitPriceFormula,
            PricingMode = pricing.PricingMode,
            UnitOptions = pricing.UnitOptions.Select(x => new ProductUnitOptionEntity
            {
                Id = x.Id,
                UnitsPerPack = x.UnitsPerPack,
                PackPrice = x.PackPrice
            }).ToList()
        };
    }
}
