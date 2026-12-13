using Core.CPQ.Auth.Contract.Dto.Accounts;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.OrganizationAccess.Contract.Dto;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Dto.Role;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.OrganizationAccess.Domain.Entities;

namespace Core.CPQ.OrganizationAccess.Application.Services.Memberships;

internal sealed class MemberDtoAssembler(
    IAccountService accountService,
    IRoleService roleService,
    IOrgStructService orgStructService)
{
    public async Task<List<MemberDto>> ToDtosAsync(
        IReadOnlyCollection<Membership> memberships,
        CancellationToken ct = default)
    {
        if (memberships.Count == 0)
            return [];

        var projections = await BuildProjectionsAsync(memberships, ct);
        var roleIds = projections.Select(x => x.Membership.RoleId).Distinct().ToList();
        var departmentIds = projections.Select(x => x.Membership.DepartmentId).Distinct().ToList();

        var roles = roleIds.Count != 0
            ? await roleService.GetRolesByIdsAsync(roleIds)
            : [];

        var departments = new List<OrgStructResponse>();
        foreach (var id in departmentIds)
        {
            var department = await orgStructService.GetById(id);
            if (department != null)
                departments.Add(department);
        }

        return projections
            .OrderBy(x => x.DisplayName)
            .Select(x => ToDto(x, roles, departments))
            .ToList();
    }

    public async Task<MemberDto> ToDtoAsync(Membership membership, CancellationToken ct = default)
    {
        return (await ToDtosAsync([membership], ct)).Single();
    }

    public async Task<Dictionary<Guid, string>> ToNameMapAsync(
        IReadOnlyCollection<Membership> memberships,
        CancellationToken ct = default)
    {
        if (memberships.Count == 0)
            return [];

        var projections = await BuildProjectionsAsync(memberships, ct);
        return projections.ToDictionary(x => x.Membership.Id, x => x.DisplayName);
    }

    public async Task<List<MemberLookupProjection>> ToLookupProjectionsAsync(
        IReadOnlyCollection<Membership> memberships,
        CancellationToken ct = default)
    {
        if (memberships.Count == 0)
            return [];

        var projections = await BuildProjectionsAsync(memberships, ct);
        return projections
            .Select(x => new MemberLookupProjection(
                x.Membership.Id,
                x.DisplayName,
                x.Email,
                x.Membership.Position))
            .ToList();
    }

    private async Task<List<MemberProjection>> BuildProjectionsAsync(
        IReadOnlyCollection<Membership> memberships,
        CancellationToken ct)
    {
        var accountIds = memberships
            .Select(x => x.AccountId)
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();

        var accounts = accountIds.Length == 0
            ? new Dictionary<Guid, AccountDto>()
            : (await accountService.GetByIdsAsync(accountIds, ct)).ToDictionary(x => x.Id);

        return memberships
            .Select(x => new MemberProjection(
                x,
                accounts.GetValueOrDefault(x.AccountId)))
            .ToList();
    }

    private static MemberDto ToDto(
        MemberProjection projection,
        IReadOnlyCollection<RoleResponse> roles,
        IReadOnlyCollection<OrgStructResponse> departments)
    {
        var membership = projection.Membership;
        var role = roles.FirstOrDefault(x => x.Id == membership.RoleId);
        var department = departments.FirstOrDefault(x => x.Id == membership.DepartmentId);

        return new MemberDto
        {
            Id = membership.Id,
            MembershipId = membership.Id,
            AccountId = membership.AccountId,
            CompanyId = membership.CompanyId,
            Fio = projection.DisplayName,
            Email = projection.Email,
            Phone = projection.Account?.Phone,
            Position = membership.Position,
            Status = membership.Status.ToString(),
            Role = new RoleInfo
            {
                Id = role?.Id ?? membership.RoleId,
                Name = role?.Name ?? "Неизвестная роль"
            },
            Department = new DepartmentInfo
            {
                Id = department?.Id ?? membership.DepartmentId,
                Name = department?.Name ?? "Неизвестный отдел"
            },
        };
    }

    private sealed record MemberProjection(Membership Membership, AccountDto? Account)
    {
        public string DisplayName => Account?.Fio
                                     ?? Account?.Email
                                     ?? Membership.AccountId.ToString();

        public string Email => Account?.Email ?? string.Empty;
    }
}

internal sealed record MemberLookupProjection(
    Guid MembershipId,
    string DisplayName,
    string Email,
    string? Position);
