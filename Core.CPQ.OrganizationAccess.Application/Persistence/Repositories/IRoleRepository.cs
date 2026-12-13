using Core.CPQ.Framework.Persistence;
using UserRole = Core.CPQ.OrganizationAccess.Domain.Entities.Role;

namespace Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;

public interface IRoleRepository : IRepository<UserRole>
{
    Task<List<UserRole>> GetByCompanyIdAsync(Guid companyId, CancellationToken ct = default);
    Task<UserRole?> GetByIdAndCompanyIdAsync(Guid id, Guid companyId, CancellationToken ct = default);
    Task<UserRole?> GetByNameAsync(string roleName, CancellationToken ct = default);
    Task<List<UserRole>> GetRolesByPermissionAsync(Guid companyId, string permission, CancellationToken ct = default);
    Task<List<UserRole>> SearchRolesAsync(Guid companyId, string searchTerm, CancellationToken ct = default);
    Task<List<UserRole>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}
