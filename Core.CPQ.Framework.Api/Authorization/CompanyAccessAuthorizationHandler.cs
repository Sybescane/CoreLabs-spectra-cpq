using Core.CPQ.Auth.Contract.Claims;
using Core.CPQ.Framework.Auth.Abstractions;
using Microsoft.AspNetCore.Authorization;

namespace Core.CPQ.Framework.Api.Authorization;

internal sealed class CompanyAccessAuthorizationHandler(ICurrentUserAccessor currentUser)
    : AuthorizationHandler<CompanyAccessRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CompanyAccessRequirement requirement)
    {
        var isPlatformToken = bool.TryParse(
            context.User.FindFirst(CpqClaimTypes.IsSuperAdminClaim)?.Value,
            out var isSuperAdmin) && isSuperAdmin;

        if (!isPlatformToken && currentUser.IsAuthenticated && currentUser.CompanyId is not null)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
