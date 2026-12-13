using Core.CPQ.OrganizationAccess.Domain.Entities;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Repositories;

internal class OrgUnitRepository(OrganizationAccessDbContext context)
    : OrganizationAccessRepository<OrgUnit>(context), IOrgUnitRepository
{
    public Task<List<OrgUnit>> GetByCompanyIdAsync(Guid companyId, CancellationToken ct = default)
    {
        return Set.Where(x => x.CompanyId == companyId).ToListAsync(ct);
    }

    public Task<OrgUnit?> GetByIdAndCompanyAsync(Guid id, Guid companyId, CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);
    }

    public Task<OrgUnit?> GetRootByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(x => x.CompanyId == companyId && x.ParentId == null, ct);
    }

    public Task<bool> HasChildrenAsync(Guid parentId, CancellationToken ct = default)
    {
        return Set.AnyAsync(x => x.ParentId == parentId, ct);
    }
}
