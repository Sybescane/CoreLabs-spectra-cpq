using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Core.CPQ.Framework.Api.Authorization;

internal sealed class CpqAuthorizationPolicyProvider(
    IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName == CpqAuthorizationPolicies.CompanyAccess)
        {
            return BuildPolicy(new CompanyAccessRequirement());
        }

        if (CpqAuthorizationPolicies.TryGetCompanyPermission(policyName, out var permissionId))
        {
            return BuildPolicy(
                new CompanyAccessRequirement(),
                new CompanyPermissionRequirement(permissionId));
        }

        if (CpqAuthorizationPolicies.TryGetCompanyFeature(policyName, out var featureId))
        {
            return BuildPolicy(
                new CompanyAccessRequirement(),
                new CompanyFeatureRequirement(featureId));
        }

        return await base.GetPolicyAsync(policyName);
    }

    private static AuthorizationPolicy BuildPolicy(params IAuthorizationRequirement[] requirements)
    {
        return new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(requirements)
            .Build();
    }
}
