using Core.CPQ.Framework.Api.ActionFilters;
using Core.CPQ.Framework.Common.Helpers;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.OrganizationAccess.Contract.Dto.Role;
using Core.CPQ.OrganizationAccess.Contract.Permissions;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Core.CPQ.OrganizationAccess.Api.Controllers.Roles;

[ApiController]
[Authorize(Policy = "AccessTokenPolicy")]
[RequirePermission(PermissionList.RoleManagementId)]
[Route("api/v1/roles")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;
    private readonly IRequestContextFactory _contextFactory;
    private readonly ILogger<RolesController> _logger;

    public RolesController(
        IRoleService roleService,
        IRequestContextFactory contextFactory,
        ILogger<RolesController> logger)
    {
        _roleService = roleService;
        _contextFactory = contextFactory;
        _logger = logger;
    }

    // GET api/v1/roles
    [HttpGet]
    public async Task<ActionResult<List<RoleResponse>>> GetRoles([FromQuery] string? search = null)
    {
        try
        {
            var searchResults = await _roleService.SearchRolesAsync(
                _contextFactory.RequireCompanyContext(),
                search);
            return Ok(searchResults);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ошибка при получении списка ролей (search={Search})", search);
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET api/v1/roles/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RoleResponse>> GetRole(Guid id)
    {
        try
        {
            var role = await _roleService.GetRoleByIdAsync(
                _contextFactory.RequireCompanyContext(),
                id);
            return Ok(role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении роли (RoleId={RoleId})", id);
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET api/v1/roles/permission/{permission}
    [HttpGet("permission/{permission}")]
    public async Task<ActionResult<List<RoleResponse>>> GetRolesByPermission(string permission)
    {
        try
        {
            var roles = await _roleService.GetRolesByPermissionAsync(
                _contextFactory.RequireCompanyContext(),
                permission);
            return Ok(roles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении ролей по праву (Permission={Permission})", permission);
            return BadRequest(new { error = ex.Message });
        }
    }


    // GET api/v1/roles/{id}/users-count
    [HttpGet("{id:guid}/users-count")]
    public async Task<ActionResult<int>> GetUsersCountByRole(Guid id)
    {
        try
        {
            var count = await _roleService.GetUsersCountByRoleAsync(
                _contextFactory.RequireCompanyContext(),
                id);
            return Ok(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении количества пользователей по роли (RoleId={RoleId})", id);
            return BadRequest(new { error = ex.Message });
        }
    }

    // GET api/v1/roles/available-permissions
    [HttpGet("available-permissions")]
    public ActionResult<List<Permission>> GetAvailablePermissions()
    {
        var permissions = PermissionList.GetAllPermissions().ToList();
        var res = permissions.Select(x => new 
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            Category = x.Category.GetEnumMemberValue()
        });
        return Ok(res);
    }

    // POST api/v1/roles
    [HttpPost]
    public async Task<ActionResult<RoleResponse>> CreateRole([FromBody] CreateRoleRequest request)
    {
        try
        {
            var role = await _roleService.CreateRoleAsync(
                _contextFactory.RequireCompanyContext(),
                request);
            return CreatedAtAction(nameof(GetRole), new { id = role.Id }, role);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Конфликт при создании роли (Name={RoleName})", request.Name);
            return Conflict(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Ошибка валидации при создании роли (Name={RoleName})", request.Name);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Неожиданная ошибка при создании роли (Name={RoleName})", request.Name);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // PUT api/v1/roles/{id}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request)
    {
        try
        {
            await _roleService.UpdateRoleInfoAsync(
                _contextFactory.RequireCompanyContext(),
                id,
                request);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Роль не найдена при обновлении (RoleId={RoleId})", id);
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Ошибка валидации при обновлении роли (RoleId={RoleId})", id);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Неожиданная ошибка при обновлении роли (RoleId={RoleId})", id);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    // DELETE api/v1/roles/{id}
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> DeleteRole(Guid id)
    {
        try
        {
            await _roleService.DeleteRoleAsync(
                _contextFactory.RequireCompanyContext(),
                id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Ошибка при удалении роли: роль не найдена (RoleId={RoleId})", id);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Неожиданная ошибка при удалении роли (RoleId={RoleId})", id);
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
