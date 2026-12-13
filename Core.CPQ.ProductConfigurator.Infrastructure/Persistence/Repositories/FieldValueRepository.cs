using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class FieldValueRepository(ProductConfiguratorDbContext context) 
    : ApplicationRepository<FieldValueEntity, FieldValue>(context), IFieldValueRepository
{
    public async Task<List<FieldValue>> GetByOwner(
        FieldValueOwnerType type,
        Guid ownerId,
        Guid companyId,
        CancellationToken ct)
    {
        var entities = await Set
            .AsNoTracking()
            .Where(x =>
                x.OwnerType == type &&
                x.OwnerId == ownerId &&
                x.CompanyId == companyId)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }
    
    public async Task<List<FieldValue>> GetByOwners(
        FieldValueOwnerType type,
        List<Guid> ownerIds,
        Guid companyId,
        CancellationToken ct)
    {
        var entities = await Set
            .AsNoTracking()
            .Where(x =>
                x.OwnerType == type &&
                ownerIds.Contains(x.OwnerId) &&
                x.CompanyId == companyId)
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public async Task<FieldValue?> GetSingle(
        FieldValueOwnerType type,
        Guid ownerId,
        Guid fieldId,
        Guid companyId,
        CancellationToken ct)
    {
        var entity = await Set
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                    x.OwnerType == type &&
                    x.OwnerId == ownerId &&
                    x.FieldId == fieldId &&
                    x.CompanyId == companyId,
                ct);

        return entity is null ? null : ToModel(entity);
    }

    public Task DeleteByOwner(
        FieldValueOwnerType type,
        Guid ownerId,
        Guid companyId,
        CancellationToken ct)
    {
        return Set
            .Where(x =>
                x.OwnerType == type &&
                x.OwnerId == ownerId &&
                x.CompanyId == companyId)
            .ExecuteDeleteAsync(ct);
    }

    public Task DeleteByOwnerField(
        FieldValueOwnerType type,
        Guid fieldId,
        Guid companyId,
        CancellationToken ct)
    {
        return Set
            .Where(x =>
                x.OwnerType == type &&
                x.FieldId == fieldId &&
                x.CompanyId == companyId)
            .ExecuteDeleteAsync(ct);
    }

    public Task DeleteByOwnerForm(
        FieldValueOwnerType type,
        Guid formId,
        Guid companyId,
        CancellationToken ct)
    {
        return Set
            .Where(x =>
                x.OwnerType == type &&
                x.FormId == formId &&
                x.CompanyId == companyId)
            .ExecuteDeleteAsync(ct);
    }

    protected override FieldValue ToModel(FieldValueEntity entity) => entity.ToModel();

    protected override FieldValueEntity ToEntity(FieldValue model) => model.ToEntity();
}
