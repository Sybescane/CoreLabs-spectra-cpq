using Core.CPQ.OrganizationAccess.Contract.Dto.Role;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.OrganizationAccess.Contract.Services;

public interface IRoleService
{
    Task<RoleResponse> CreateRoleAsync(CompanyContext company, CreateRoleRequest request);
    Task<RoleResponse> CreateRoleAsync(CreateRoleRequest request, Guid companyId);
    Task<RoleResponse> GetRoleByIdAsync(CompanyContext company, Guid roleId);
    Task<RoleResponse?> GetRoleByIdAndCompanyAsync(Guid roleId, Guid companyId);
    Task<List<RoleResponse>> GetAllRolesAsync(CompanyContext company);
    Task<List<RoleResponse>> SearchRolesAsync(CompanyContext company, string? searchTerm);
    Task<List<RoleResponse>> GetRolesByPermissionAsync(CompanyContext company, string permission);
    Task UpdateRoleInfoAsync(CompanyContext company, Guid roleId, UpdateRoleRequest request);
    Task DeleteRoleAsync(CompanyContext company, Guid roleId);
    Task<int> GetUsersCountByRoleAsync(CompanyContext company, Guid roleId);
    Task<List<RoleResponse>> GetRolesByIdsAsync(IEnumerable<Guid> ids);
}
