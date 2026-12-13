using Core.CPQ.ProductConfigurator.Domain.Fields;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IFieldValueRepository : IApplicationRepository<FieldValue>
{
    Task<List<FieldValue>> GetByOwner(FieldValueOwnerType type, Guid ownerId, Guid companyId, CancellationToken ct);
    Task<List<FieldValue>> GetByOwners(FieldValueOwnerType type, List<Guid> ownerIds, Guid companyId, CancellationToken ct);
    Task<FieldValue?> GetSingle(FieldValueOwnerType type, Guid ownerId, Guid fieldId, Guid companyId, CancellationToken ct);
    Task DeleteByOwner(FieldValueOwnerType type, Guid ownerId, Guid companyId, CancellationToken ct);
    Task DeleteByOwnerForm(FieldValueOwnerType type, Guid formId, Guid companyId, CancellationToken ct);
    Task DeleteByOwnerField(FieldValueOwnerType type, Guid fieldId, Guid companyId, CancellationToken ct);
}
