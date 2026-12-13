using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.OrganizationAccess.Api;

public static class OrganizationAccessApiExtensions
{
    public static IMvcBuilder AddOrganizationAccessControllers(this IMvcBuilder mvcBuilder)
    {
        mvcBuilder.AddApplicationPart(typeof(OrganizationAccessApiAssemblyMarker).Assembly);
        return mvcBuilder;
    }
}
