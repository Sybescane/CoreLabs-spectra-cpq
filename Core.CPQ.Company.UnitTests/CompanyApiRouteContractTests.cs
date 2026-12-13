using Core.CPQ.Company.API.Host.Authorization;
using Core.CPQ.Company.API.Host.Endpoints;

namespace Core.CPQ.Company.UnitTests;

public sealed class CompanyApiRouteContractTests
{
    [Theory]
    [InlineData(CompanyApiEndpoints.CompaniesRoute, "/api/v1/companies")]
    [InlineData(CompanyApiEndpoints.SystemFeaturesRoute, "/api/v1/system-features")]
    [InlineData(CompanyApiEndpoints.AuthRoute, "/api/v1/auth")]
    public void Company_api_exposes_domain_routes(string actualRoute, string expectedRoute)
    {
        Assert.Equal(expectedRoute, actualRoute);
    }

    [Theory]
    [InlineData(CompanyApiEndpoints.CompaniesRoute)]
    [InlineData(CompanyApiEndpoints.SystemFeaturesRoute)]
    [InlineData(CompanyApiEndpoints.AuthRoute)]
    public void Company_api_does_not_use_authorization_segment_in_route(string actualRoute)
    {
        Assert.DoesNotContain("/admin/", actualRoute);
    }

    [Fact]
    public void Company_api_uses_platform_admin_policy_for_protected_operations()
    {
        Assert.Equal("PlatformAdmin", CpqAuthorizationPolicies.PlatformAdmin);
    }
}
