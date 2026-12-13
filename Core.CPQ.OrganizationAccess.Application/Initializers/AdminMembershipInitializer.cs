using Core.CPQ.Framework.IoC;
using Core.CPQ.OrganizationAccess.Contract.Config;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.OrganizationAccess.Application.Initializers;

internal class AdminMembershipInitializer(
    ILogger<AdminMembershipInitializer> logger,
    AdminMembershipConfig adminMembershipConfig,
    IAdminMembershipBootstrapService adminMembershipBootstrapService)
    : IInitializer
{
    public async Task Initialize()
    {
        logger.LogInformation("Starting Admin membership resources initializer");

        if (!adminMembershipConfig.NeedToCreateAdmin)
        {
            logger.LogInformation("Admin membership creation is disabled. Skipping admin membership resources initialization.");
            return;
        }

        var resources = await adminMembershipBootstrapService.EnsurePlatformAdminResourcesAsync();
        logger.LogInformation(
            "Admin membership resources initialized: Company={CompanyId}, Role={RoleId}, Department={DepartmentId}",
            resources?.CompanyId,
            resources?.RoleId,
            resources?.DepartmentId);
    }
}
