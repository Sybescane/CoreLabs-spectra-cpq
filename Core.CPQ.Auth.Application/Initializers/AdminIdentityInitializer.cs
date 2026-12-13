using Core.CPQ.Auth.Contract.Config;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Framework.IoC;
using Core.CPQ.OrganizationAccess.Contract.Config;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.Auth.Initializers;

internal class AdminIdentityInitializer(
    ILogger<AdminIdentityInitializer> logger,
    AdminMembershipConfig adminMembershipConfig,
    AdminIdentityConfig adminIdentityConfig,
    IAccountProvisioningService accountProvisioningService,
    IAdminMembershipBootstrapService adminMembershipBootstrapService)
    : IInitializer
{
    public async Task Initialize()
    {
        logger.LogInformation("Starting Admin Identity initializer");

        if (!adminMembershipConfig.NeedToCreateAdmin)
        {
            logger.LogInformation("Admin membership creation is disabled. Skipping admin identity initialization.");
            return;
        }

        var account = await accountProvisioningService.EnsureLocalAccountAsync(
            adminMembershipConfig.Email,
            adminMembershipConfig.FIO,
            adminIdentityConfig.Password,
            isPlatformAdmin: true);

        var bootstrap = await adminMembershipBootstrapService.EnsurePlatformAdminMembershipAsync(
            account.Id,
            account.Email,
            account.Fio);

        logger.LogInformation(
            "Admin account initialized for email: {Email}, membership: {MembershipId}, company: {CompanyId}",
            adminMembershipConfig.Email,
            bootstrap?.MembershipId,
            bootstrap?.CompanyId);
    }
}
