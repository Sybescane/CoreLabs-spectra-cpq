using Core.CPQ.Framework.Api.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Core.CPQ.Framework.Api.ActionFilters;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class RequirePermissionAttribute : AuthorizeAttribute
{
    public string PermissionId { get; }

    public RequirePermissionAttribute(string permissionId)
    {
        PermissionId = permissionId;
        Policy = CpqAuthorizationPolicies.CompanyPermission(permissionId);
    }
}
