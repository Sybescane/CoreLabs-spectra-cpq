using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Results;
using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;
using Core.CPQ.OrganizationAccess.Contract.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.OrganizationAccess.Api.Controllers.Members;

[ApiController]
[Authorize]
[Route("api/v1/member-lookup")]
public class MemberLookupController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? search,
        [FromQuery] int limit = 20,
        [FromQuery] string? lastFio = null,
        [FromQuery] Guid? lastMembershipId = null,
        CancellationToken ct = default)
    {
        var result = await dispatcher.Query(
            new SearchMemberLookupQuery(
                contextFactory.RequireRequestContext(),
                search,
                lastFio,
                lastMembershipId,
                limit),
            ct);

        return result switch
        {
            MemberSearchCursorResponse response => Ok(response),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await dispatcher.Query(
            new GetMemberLookupQuery(contextFactory.RequireCompanyContext(), id),
            ct);

        return result switch
        {
            MemberLookupDto dto => Ok(dto),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }
}
