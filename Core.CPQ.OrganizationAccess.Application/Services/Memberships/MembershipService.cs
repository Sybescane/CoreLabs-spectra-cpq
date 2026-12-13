using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Application.Persistence;
using Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.OrganizationAccess.Domain.Entities;
using Core.CPQ.OrganizationAccess.Domain.Enums;

namespace Core.CPQ.OrganizationAccess.Application.Services.Memberships;

internal sealed class MembershipService(
    IMembershipRepository membershipRepository,
    IRoleService roleService,
    IOrgStructService orgStructService,
    IOrganizationAccessUnitOfWork unitOfWork)
    : IMembershipService
{
    public async Task<MembershipDto?> GetByIdAsync(Guid membershipId, CancellationToken ct = default)
    {
        var membership = await membershipRepository.GetByIdAsync(membershipId, ct);
        return membership is null ? null : ToDto(membership);
    }

    public async Task<MembershipDto?> GetByAccountAndCompanyAsync(
        Guid accountId,
        Guid companyId,
        CancellationToken ct = default)
    {
        var membership = await membershipRepository.GetByAccountAndCompanyAsync(accountId, companyId, ct);
        return membership is null ? null : ToDto(membership);
    }

    public async Task<List<MembershipDto>> GetByAccountAsync(Guid accountId, CancellationToken ct = default)
    {
        var memberships = await membershipRepository.GetByAccountAsync(accountId, ct);
        return memberships.Select(ToDto).ToList();
    }

    public async Task<List<MembershipDto>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        var memberships = await membershipRepository.GetByCompanyAsync(companyId, ct);
        return memberships.Select(ToDto).ToList();
    }

    public Task<int> CountActiveByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        return membershipRepository.CountActiveByCompanyAsync(companyId, ct);
    }

    public async Task<MembershipDto> CreateFromInvitationAsync(
        Guid accountId,
        Guid companyId,
        Guid roleId,
        Guid departmentId,
        string? position,
        CancellationToken ct = default)
    {
        var existingMembership = await membershipRepository.GetByAccountAndCompanyAsync(accountId, companyId, ct);
        if (existingMembership is not null)
            throw new InvalidOperationException("Account is already a member of this company");

        var role = await roleService.GetRoleByIdAndCompanyAsync(roleId, companyId);
        if (role is null)
            throw new InvalidOperationException($"Роль с ID '{roleId}' не найдена");

        var department = await orgStructService.GetById(departmentId);
        if (department is null)
            throw new InvalidOperationException($"Департамент с ID '{departmentId}' не найден");

        var membership = new Membership
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            CompanyId = companyId,
            RoleId = roleId,
            DepartmentId = departmentId,
            Position = position,
            Status = MembershipStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await membershipRepository.AddAsync(membership, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ToDto(membership);
    }

    private static MembershipDto ToDto(Membership membership)
    {
        return new MembershipDto(
            membership.Id,
            membership.AccountId,
            membership.CompanyId,
            membership.RoleId,
            membership.DepartmentId,
            membership.Position,
            membership.Status.ToString(),
            membership.CreatedAt);
    }
}
