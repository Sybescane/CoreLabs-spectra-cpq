using Core.CPQ.Framework.Context;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.OrganizationAccess.Application.Persistence;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Services;

namespace Core.CPQ.OrganizationAccess.Application.Services.Memberships;

internal sealed class MembershipManagementService(
    IMembershipRepository membershipRepository,
    IOrganizationAccessUnitOfWork unitOfWork,
    IAccountService accountService,
    IRoleService roleService)
    : IMembershipManagementService
{
    public Task<int> CountByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        return membershipRepository.CountActiveByCompanyAsync(companyId, ct);
    }

    public async Task UpdateMemberInfoAsync(CompanyContext company, Guid memberId, UpdateMemberRequest request)
    {
        var companyId = company.CompanyId;

        var role = await roleService.GetRoleByIdAndCompanyAsync(request.RoleId, companyId);
        if (role is null)
            throw new InvalidOperationException($"Роль с ID '{request.RoleId}' не найдена");

        var membership = await membershipRepository.GetByIdAndCompanyAsync(companyId: companyId, membershipId: memberId);
        if (membership is null)
            throw new InvalidOperationException($"Участник с ID '{memberId}' не найден");

        MemberValidator.ValidateMemberInfo(request.Fio, request.Position);

        membership.Position = request.Position;
        membership.RoleId = request.RoleId;
        membership.DepartmentId = request.DepartmentId;
        membershipRepository.Update(membership);

        await accountService.UpdateProfileAsync(
            membership.AccountId,
            request.Fio,
            request.Phone);

        await unitOfWork.SaveChangesAsync();
    }
}
