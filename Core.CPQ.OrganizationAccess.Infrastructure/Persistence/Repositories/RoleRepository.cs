using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using UserRole = Core.CPQ.OrganizationAccess.Domain.Entities.Role;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Repositories;

internal class RoleRepository(OrganizationAccessDbContext context)
    : OrganizationAccessRepository<UserRole>(context), IRoleRepository
{
    public Task<List<UserRole>> GetByCompanyIdAsync(Guid companyId, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);
    }

    public Task<UserRole?> GetByIdAndCompanyIdAsync(Guid id, Guid companyId, CancellationToken ct = default)
    {
        return Set
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);
    }

    public Task<UserRole?> GetByNameAsync(string roleName, CancellationToken ct = default)
    {
        return Set
            .FirstOrDefaultAsync(x => x.Name == roleName, ct);
    }

    public Task<List<UserRole>> GetRolesByPermissionAsync(Guid companyId, string permission, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.CompanyId == companyId && x.Permissions.Contains(permission))
            .ToListAsync(ct);
    }

    public Task<List<UserRole>> SearchRolesAsync(Guid companyId, string searchTerm, CancellationToken ct = default)
    {
        var term = searchTerm.ToLower();
        return Set
            .Where(x => x.CompanyId == companyId &&
                        (x.Name.ToLower().Contains(term) ||
                         (x.Description != null && x.Description.ToLower().Contains(term))))
            .ToListAsync(ct);
    }

    public Task<List<UserRole>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        return Set
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(ct);
    }
}
