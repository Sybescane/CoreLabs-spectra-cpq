using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Results;
using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Contract.Dto.Profile;
using Core.CPQ.OrganizationAccess.Contract.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.OrganizationAccess.Api.Controllers.Profile;

[ApiController]
[Authorize]
[Route("api/v1/me")]
public class ProfileController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCurrent(CancellationToken ct)
    {
        var result = await dispatcher.Query(
            new GetCurrentUserInfoQuery(contextFactory.RequireRequestContext()),
            ct);

        return result switch
        {
            CurrentUserInfoResponse response => Ok(response),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }
}
