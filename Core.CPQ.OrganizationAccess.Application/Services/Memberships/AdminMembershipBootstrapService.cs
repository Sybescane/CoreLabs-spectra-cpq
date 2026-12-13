using Core.CPQ.Company.Contract;
using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Application.Persistence;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Contract.Config;
using Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Dto.OrgStruct;
using Core.CPQ.OrganizationAccess.Contract.Permissions;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.OrganizationAccess.Domain.Entities;
using Core.CPQ.OrganizationAccess.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.OrganizationAccess.Application.Services.Memberships;

internal sealed class AdminMembershipBootstrapService(
    ILogger<AdminMembershipBootstrapService> logger,
    AdminMembershipConfig adminMembershipConfig,
    IAdminCompanyInitializer adminCompanyInitializer,
    IRoleRepository roleRepository,
    IOrgStructService orgStructService,
    IMembershipRepository membershipRepository,
    IOrganizationAccessUnitOfWork unitOfWork)
    : IAdminMembershipBootstrapService
{
    public async Task<AdminMembershipBootstrapResult?> EnsurePlatformAdminResourcesAsync(CancellationToken ct = default)
    {
        if (!adminMembershipConfig.NeedToCreateAdmin)
            return null;

        var companyId = await adminCompanyInitializer.Initialize();
        adminMembershipConfig.CompanyId = companyId.ToString();

        var roleId = await EnsureRoleAsync(companyId, ct);
        var departmentId = await EnsureDepartmentAsync(companyId);

        await unitOfWork.SaveChangesAsync(ct);

        return new AdminMembershipBootstrapResult(companyId, roleId, departmentId, null);
    }

    public async Task<AdminMembershipBootstrapResult?> EnsurePlatformAdminMembershipAsync(
        Guid accountId,
        string email,
        string fio,
        CancellationToken ct = default)
    {
        if (!adminMembershipConfig.NeedToCreateAdmin)
            return null;

        if (accountId == Guid.Empty)
            throw new ArgumentException("Account id is required.", nameof(accountId));

        var resources = await EnsurePlatformAdminResourcesAsync(ct)
                        ?? throw new InvalidOperationException("Admin membership bootstrap is disabled.");

        var existingMembership = await membershipRepository.GetByAccountAndCompanyAsync(
            accountId,
            resources.CompanyId,
            ct);

        if (existingMembership is not null)
        {
            logger.LogInformation(
                "Platform admin membership already exists for account {AccountId} and company {CompanyId}",
                accountId,
                resources.CompanyId);

            return resources with { MembershipId = existingMembership.Id };
        }

        var membership = new Membership
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            CompanyId = resources.CompanyId,
            RoleId = resources.RoleId,
            DepartmentId = resources.DepartmentId,
            Position = "Администратор системы",
            Status = MembershipStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await membershipRepository.AddAsync(membership, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Created platform admin membership {MembershipId} for {Fio} ({Email})",
            membership.Id,
            fio,
            email);

        return resources with { MembershipId = membership.Id };
    }

    private async Task<Guid> EnsureRoleAsync(Guid companyId, CancellationToken ct)
    {
        const string roleName = "Роль первого пользователя";

        var existingRole = (await roleRepository.GetByCompanyIdAsync(companyId, ct))
            .FirstOrDefault(x => x.Name == roleName);

        if (existingRole is not null)
            return existingRole.Id;

        var newRole = new Role
        {
            Id = Guid.NewGuid(),
            Name = roleName,
            Description = "Эта роль выдается при инициализации приложения первому пользователю, чтобы он мог настроить систему.",
            Permissions = PermissionList.GetAllPermissionIds().ToList(),
            CompanyId = companyId
        };

        await roleRepository.AddAsync(newRole, ct);
        logger.LogInformation("Created initial role {RoleName} with ID {RoleId}", roleName, newRole.Id);

        return newRole.Id;
    }

    private async Task<Guid> EnsureDepartmentAsync(Guid companyId)
    {
        const string departmentName = "Головной офис";

        var tree = await orgStructService.GetTreeAsync(new CompanyContext(companyId));
        var existingRoot = tree.FirstOrDefault(x => x.ParentId == null);

        if (existingRoot is not null)
            return existingRoot.Id;

        var departmentId = await orgStructService.CreateAsync(companyId, new CreateOrgStructDto(departmentName, null));
        logger.LogInformation("Created initial department {DepartmentName} with ID {DepartmentId}",
            departmentName,
            departmentId);

        return departmentId;
    }
}
