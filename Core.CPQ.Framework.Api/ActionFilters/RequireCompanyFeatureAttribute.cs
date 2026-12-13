using Core.CPQ.Framework.Api.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Core.CPQ.Framework.Api.ActionFilters;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class RequireCompanyFeatureAttribute : AuthorizeAttribute
{
    public string FeatureId { get; }

    public RequireCompanyFeatureAttribute(string featureId)
    {
        FeatureId = featureId;
        Policy = CpqAuthorizationPolicies.CompanyFeature(featureId);
    }
}
