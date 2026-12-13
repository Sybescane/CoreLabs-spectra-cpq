using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Contract.Dto.Role;
using Core.CPQ.OrganizationAccess.Contract.Permissions;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.OrganizationAccess.Application.Persistence;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using UserRole = Core.CPQ.OrganizationAccess.Domain.Entities.Role;

namespace Core.CPQ.OrganizationAccess.Application.Services.Roles;

internal class RoleService(
    IRoleRepository roleRepository,
    IOrganizationAccessUnitOfWork unitOfWork,
    IMembershipRepository membershipRepository)
    : IRoleService
{
    /// <summary>
    /// Создать роль
    /// </summary>
    public async Task<RoleResponse> CreateRoleAsync(CompanyContext company, CreateRoleRequest request)
    {
        return await CreateRoleInternalAsync(request, company.CompanyId);
    }

    public async Task<RoleResponse> CreateRoleAsync(CreateRoleRequest request, Guid companyId)
    {
        return await CreateRoleInternalAsync(request, companyId);
    }
    
    private async Task<RoleResponse> CreateRoleInternalAsync(CreateRoleRequest request, Guid companyId)
    {
        ArgumentException.ThrowIfNullOrEmpty(request.Name, nameof(request.Name));

        RoleValidator.ValidateRoleName(request.Name);
        RoleValidator.ValidatePermissions(request.Permissions ?? []);

        var existingRole = await roleRepository.GetByNameAsync(request.Name);
        if (existingRole != null && existingRole.CompanyId == companyId)
        {
            throw new InvalidOperationException(
                $"Роль с названием '{request.Name}' уже существует в данной компании");
        }

        var role = new UserRole
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Permissions = request.Permissions?.Distinct().ToList() ?? [],
        };

        await roleRepository.AddAsync(role);
        await unitOfWork.SaveChangesAsync();

        return MapToResponse(role);
    }

    /// <summary>
    /// Получить роль по айди (привязка к текущему пользователю)
    /// </summary>
    public async Task<RoleResponse> GetRoleByIdAsync(CompanyContext company, Guid roleId)
    {
        ArgumentNullException.ThrowIfNull(roleId, nameof(roleId));

        var companyId = company.CompanyId;

        var role = await roleRepository.GetByIdAndCompanyIdAsync(roleId, companyId);
        if (role == null)
        {
            throw new InvalidOperationException($"Роль с ID '{roleId}' не найдена");
        }

        return MapToResponse(role);
    }

    /// <summary>
    /// Получить роль по айди и компании (без привязки к текущему пользователю)
    /// </summary>
    public async Task<RoleResponse?> GetRoleByIdAndCompanyAsync(Guid roleId, Guid companyId)
    {
        var role = await roleRepository.GetByIdAndCompanyIdAsync(roleId, companyId);
        return role is null ? null : MapToResponse(role);
    }

    /// <summary>
    /// Получить роли по списку Id
    /// </summary>
    public async Task<List<RoleResponse>> GetRolesByIdsAsync(IEnumerable<Guid> ids)
    {
        var roles = await roleRepository.GetByIdsAsync(ids);
        return roles.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Получить все роли в компании
    /// </summary>
    public async Task<List<RoleResponse>> GetAllRolesAsync(CompanyContext company)
    {
        var roles = await roleRepository.GetByCompanyIdAsync(company.CompanyId);
        return roles.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Поиск роли по строке
    /// </summary>
    public async Task<List<RoleResponse>> SearchRolesAsync(CompanyContext company, string? searchTerm = null)
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var roles = await roleRepository.SearchRolesAsync(company.CompanyId, searchTerm.Trim());
            return roles.Select(MapToResponse).ToList();
        }

        return await GetAllRolesAsync(company);
    }

    /// <summary>
    /// Получить роли по правам
    /// </summary>
    public async Task<List<RoleResponse>> GetRolesByPermissionAsync(CompanyContext company, string permission)
    {
        ArgumentException.ThrowIfNullOrEmpty(permission, nameof(permission));
        if (!PermissionList.GetAllPermissionNames().ToList().Contains(permission))
        {
            throw new ArgumentException($"Неизвестное право доступа: '{permission}'");
        }

        var roles = await roleRepository.GetRolesByPermissionAsync(company.CompanyId, permission);
        return roles.Select(MapToResponse).ToList();
    }

    /// <summary>
    /// Обновить информацию о роли
    /// </summary>
    public async Task UpdateRoleInfoAsync(CompanyContext company, Guid roleId, UpdateRoleRequest request)
    {
        ArgumentNullException.ThrowIfNull(roleId, nameof(roleId));
        var companyId = company.CompanyId;

        ArgumentException.ThrowIfNullOrEmpty(request.Name, request.Name);
        RoleValidator.ValidateRoleName(request.Name);
        RoleValidator.ValidatePermissions(request.Permissions ?? []);

       
        var role = await roleRepository.GetByIdAndCompanyIdAsync(roleId, companyId);
        if (role == null)
        {
            throw new InvalidOperationException($"Роль с ID '{roleId}' не найдена");
        }

        var uniquePermissions = request.Permissions?.Distinct().ToList() ?? [];
        var existingRoleWithName = await roleRepository.GetByNameAsync(request.Name);
        if (existingRoleWithName != null && existingRoleWithName.Id != roleId)
        {
            throw new InvalidOperationException($"Роль с названием '{request.Name}' уже существует");
        }

        role.Name = request.Name.Trim();
        role.Description = request.Description?.Trim() ?? string.Empty;
        role.Permissions = uniquePermissions;

        roleRepository.Update(role);
        await unitOfWork.SaveChangesAsync();
    }

    /// <summary>
    /// Удалить роль
    /// </summary>
    public async Task DeleteRoleAsync(CompanyContext company, Guid roleId)
    {
        ArgumentNullException.ThrowIfNull(roleId, nameof(roleId));
        var companyId = company.CompanyId;

        var role = await roleRepository.GetByIdAndCompanyIdAsync(roleId, companyId);
        if (role == null)
        {
            throw new InvalidOperationException($"Роль с ID '{roleId}' не найдена");
        }

        var usersWithRoleCount = await membershipRepository.CountActiveByCompanyAndRoleAsync(companyId, roleId);
        if (usersWithRoleCount != 0)
        {
            throw new InvalidOperationException(
                $"Нельзя удалить роль, которая назначена пользователям. Количество пользователей с этой ролью: {usersWithRoleCount}");
        }

        roleRepository.Delete(role);
        await unitOfWork.SaveChangesAsync();
    }

    /// <summary>
    /// Получить количество пользователей с такой ролью
    /// </summary>
    public async Task<int> GetUsersCountByRoleAsync(CompanyContext company, Guid roleId)
    {
        ArgumentNullException.ThrowIfNull(roleId, nameof(roleId));
        var companyId = company.CompanyId;

        var role = await roleRepository.GetByIdAndCompanyIdAsync(roleId, companyId);
        if (role == null)
        {
            throw new InvalidOperationException($"Роль с ID '{roleId}' не найдена");
        }

        return await membershipRepository.CountActiveByCompanyAndRoleAsync(companyId, roleId);
    }

    private static RoleResponse MapToResponse(Core.CPQ.OrganizationAccess.Domain.Entities.Role role)
    {
        return new RoleResponse
        {
            Id = role.Id,
            CompanyId = role.CompanyId,
            Name = role.Name,
            Description = role.Description,
            Permissions = role.Permissions
        };
    }
}
