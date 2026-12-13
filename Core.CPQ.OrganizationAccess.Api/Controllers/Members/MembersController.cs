using Core.CPQ.Framework.Api.ActionFilters;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Results;
using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Contract.Commands;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Permissions;
using Core.CPQ.OrganizationAccess.Contract.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.OrganizationAccess.Api.Controllers.Members;

[ApiController]
[Authorize]
[Route("api/v1/members")]
public class MembersController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory)
    : ControllerBase
{
    [HttpGet]
    [RequirePermission(PermissionList.MemberManagementId)]
    public async Task<IActionResult> GetMembers(
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var result = await dispatcher.Query(
            new GetMembersQuery(contextFactory.RequireCompanyContext(), search),
            ct);

        return result switch
        {
            List<MemberDto> members => Ok(members),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionList.MemberManagementId)]
    public async Task<IActionResult> GetMember(Guid id, CancellationToken ct = default)
    {
        var result = await dispatcher.Query(
            new GetMemberQuery(contextFactory.RequireCompanyContext(), id),
            ct);

        return result switch
        {
            MemberDto member => Ok(member),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpGet("department/{department:guid}")]
    [RequirePermission(PermissionList.MemberManagementId)]
    public async Task<IActionResult> GetMembersByDepartment(Guid department, CancellationToken ct = default)
    {
        var result = await dispatcher.Query(
            new GetMembersByDepartmentQuery(contextFactory.RequireCompanyContext(), department),
            ct);

        return result switch
        {
            List<MemberDto> members => Ok(members),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpGet("role/{roleId:guid}")]
    [RequirePermission(PermissionList.MemberManagementId)]
    public async Task<IActionResult> GetMembersByRole(Guid roleId, CancellationToken ct = default)
    {
        var result = await dispatcher.Query(
            new GetMembersByRoleQuery(contextFactory.RequireCompanyContext(), roleId),
            ct);

        return result switch
        {
            List<MemberDto> members => Ok(members),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionList.MemberManagementId)]
    public async Task<IActionResult> UpdateMember(
        Guid id,
        [FromBody] UpdateMemberRequest request,
        CancellationToken ct = default)
    {
        var result = await dispatcher.Send(
            new UpdateMemberCommand(contextFactory.RequireCompanyContext(), id, request),
            ct);

        return result switch
        {
            Success => Ok(),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }
}
