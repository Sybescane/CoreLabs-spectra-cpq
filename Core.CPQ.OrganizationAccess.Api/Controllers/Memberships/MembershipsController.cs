using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.OrganizationAccess.Api.Controllers.Memberships;

[ApiController]
[Authorize]
[Route("api/v1/memberships")]
public class MembershipsController(
    ICurrentUserAccessor currentUserAccessor,
    IMembershipService membershipService)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MembershipDto>>> GetCurrentAccountMemberships(
        CancellationToken ct)
    {
        var accountId = currentUserAccessor.AccountId;
        if (!accountId.HasValue)
            return Unauthorized(new { error = "Account ID not found in token." });

        var memberships = await membershipService.GetByAccountAsync(accountId.Value, ct);
        return Ok(memberships);
    }
}
