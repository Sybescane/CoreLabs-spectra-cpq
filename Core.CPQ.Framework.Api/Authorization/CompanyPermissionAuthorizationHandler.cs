using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.OrganizationAccess.Contract.Permissions;
using Microsoft.AspNetCore.Authorization;

namespace Core.CPQ.Framework.Api.Authorization;

internal sealed class CompanyPermissionAuthorizationHandler(ICurrentUserAccessor currentUser)
    : AuthorizationHandler<CompanyPermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CompanyPermissionRequirement requirement)
    {
        var permission = PermissionList.GetById(requirement.PermissionId);
        if (permission is null)
        {
            throw new InvalidOperationException(
                $"Permission with id '{requirement.PermissionId}' is not registered in PermissionList");
        }

        if (currentUser.IsAuthenticated
            && currentUser.CompanyId is not null
            && currentUser.Permissions.Contains(permission.Id))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
