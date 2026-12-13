using Core.CPQ.Framework.Persistence;
using Core.CPQ.OrganizationAccess.Domain.Entities;

namespace Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;

public interface IOrgUnitRepository : IRepository<OrgUnit>
{
    Task<List<OrgUnit>> GetByCompanyIdAsync(Guid companyId, CancellationToken ct = default);
    Task<OrgUnit?> GetByIdAndCompanyAsync(Guid id, Guid companyId, CancellationToken ct = default);
    Task<OrgUnit?> GetRootByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task<bool> HasChildrenAsync(Guid parentId, CancellationToken ct = default);
}
