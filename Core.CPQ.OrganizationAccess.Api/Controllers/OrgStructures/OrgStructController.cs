using Core.CPQ.Framework.Api.ActionFilters;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.OrganizationAccess.Contract.Dto.OrgStruct;
using Core.CPQ.OrganizationAccess.Contract.Dto;
using Core.CPQ.OrganizationAccess.Contract.Permissions;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.OrganizationAccess.Api.Controllers.OrgStructures;

[ApiController]
[Route("api/v1/org-struct")]
[Authorize(Policy = "AccessTokenPolicy")]
public class OrgStructController(
    IRequestContextFactory contextFactory,
    IOrgStructService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<OrgStructResponse>), 200)]
    public async Task<ActionResult<List<OrgStructResponse>>> GetTree()
    {
        var tree = await service.GetTreeAsync(contextFactory.RequireCompanyContext());
        return Ok(tree);
    }

    [HttpPost]
    [RequirePermission(PermissionList.DepartmentManagementId)]
    [ProducesResponseType(201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> Create([FromBody] CreateOrgStructDto dto)
    {
        var company = contextFactory.RequireCompanyContext();
        var createdId = await service.CreateAsync(company.CompanyId, dto);
        return CreatedAtAction(nameof(GetTree), new { id = createdId });
    }

    [HttpDelete]
    [RequirePermission(PermissionList.DepartmentManagementId)]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> Delete([FromBody] DeleteOrgStructDto dto)
    {
        await service.DeleteAsync(contextFactory.RequireCompanyContext(), dto);
        return Ok();
    }

    [HttpPut("move")]
    [RequirePermission(PermissionList.DepartmentManagementId)]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> Move([FromBody] MoveOrgStructDto dto)
    {
        await service.MoveAsync(contextFactory.RequireCompanyContext(), dto);
        return Ok();
    }

    [HttpPut("rename")]
    [RequirePermission(PermissionList.DepartmentManagementId)]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult> Rename([FromBody] UpdateOrgStructDto dto)
    {
        await service.UpdateAsync(contextFactory.RequireCompanyContext(), dto);
        return Ok();
    }
}
