using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;
using Core.CPQ.OrganizationAccess.Domain.Entities;
using Core.CPQ.OrganizationAccess.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.OrganizationAccess.Infrastructure.Persistence.Repositories;

internal sealed class MembershipRepository(OrganizationAccessDbContext context)
    : OrganizationAccessRepository<Membership>(context), IMembershipRepository
{
    public Task<Membership?> GetByAccountAndCompanyAsync(
        Guid accountId,
        Guid companyId,
        CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(
            x => x.AccountId == accountId && x.CompanyId == companyId,
            ct);
    }

    public Task<List<Membership>> GetByAccountAsync(Guid accountId, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.AccountId == accountId)
            .ToListAsync(ct);
    }

    public Task<List<Membership>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);
    }

    public Task<List<Membership>> GetActiveByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.CompanyId == companyId && x.Status == MembershipStatus.Active)
            .ToListAsync(ct);
    }

    public Task<List<Membership>> GetActiveByCompanyAndIdsAsync(
        Guid companyId,
        IReadOnlyCollection<Guid> membershipIds,
        CancellationToken ct = default)
    {
        return Set
            .Where(x => x.CompanyId == companyId
                        && membershipIds.Contains(x.Id)
                        && x.Status == MembershipStatus.Active)
            .ToListAsync(ct);
    }

    public Task<List<Membership>> GetActiveByCompanyAndRoleAsync(
        Guid companyId,
        Guid roleId,
        CancellationToken ct = default)
    {
        return Set
            .Where(x => x.CompanyId == companyId
                        && x.RoleId == roleId
                        && x.Status == MembershipStatus.Active)
            .ToListAsync(ct);
    }

    public Task<List<Membership>> GetActiveByCompanyAndDepartmentAsync(
        Guid companyId,
        Guid departmentId,
        CancellationToken ct = default)
    {
        return Set
            .Where(x => x.CompanyId == companyId
                        && x.DepartmentId == departmentId
                        && x.Status == MembershipStatus.Active)
            .ToListAsync(ct);
    }

    public Task<Membership?> GetByIdAndCompanyAsync(
        Guid membershipId,
        Guid companyId,
        CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(
            x => x.Id == membershipId && x.CompanyId == companyId,
            ct);
    }

    public Task<int> CountActiveByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        return Set.CountAsync(
            x => x.CompanyId == companyId && x.Status == MembershipStatus.Active,
            ct);
    }

    public Task<int> CountActiveByCompanyAndRoleAsync(
        Guid companyId,
        Guid roleId,
        CancellationToken ct = default)
    {
        return Set.CountAsync(
            x => x.CompanyId == companyId
                 && x.RoleId == roleId
                 && x.Status == MembershipStatus.Active,
            ct);
    }
}
