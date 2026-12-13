using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Features;
using Microsoft.AspNetCore.Authorization;

namespace Core.CPQ.Framework.Api.Authorization;

internal sealed class CompanyFeatureAuthorizationHandler(
    ICurrentUserAccessor currentUser,
    IFeatureChecker featureChecker,
    ISystemFeatureCatalog featureCatalog)
    : AuthorizationHandler<CompanyFeatureRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CompanyFeatureRequirement requirement)
    {
        var feature = featureCatalog.GetById(requirement.FeatureId);
        if (feature is null)
        {
            throw new InvalidOperationException(
                $"System feature with id '{requirement.FeatureId}' is not registered in system feature catalog");
        }

        if (!currentUser.IsAuthenticated || currentUser.CompanyId is not { } companyId)
        {
            return;
        }

        if (await featureChecker.HasFeatureAsync(companyId, feature.Id))
        {
            context.Succeed(requirement);
        }
    }
}
