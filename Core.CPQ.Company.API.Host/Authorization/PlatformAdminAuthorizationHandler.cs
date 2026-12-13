using Core.CPQ.Company.API.Host.Context;
using Microsoft.AspNetCore.Authorization;

namespace Core.CPQ.Company.API.Host.Authorization;

internal sealed class PlatformAdminAuthorizationHandler(
    ICurrentPlatformAdminAccessor currentPlatformAdmin)
    : AuthorizationHandler<PlatformAdminRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PlatformAdminRequirement requirement)
    {
        if (currentPlatformAdmin.IsAuthenticated && currentPlatformAdmin.IsPlatformAdmin)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
