using Core.CPQ.Framework.Persistence;
using Core.CPQ.OrganizationAccess.Domain.Entities;

namespace Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;

public interface IMembershipRepository : IRepository<Membership>
{
    Task<Membership?> GetByAccountAndCompanyAsync(
        Guid accountId,
        Guid companyId,
        CancellationToken ct = default);

    Task<List<Membership>> GetByAccountAsync(Guid accountId, CancellationToken ct = default);
    Task<List<Membership>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task<List<Membership>> GetActiveByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task<List<Membership>> GetActiveByCompanyAndIdsAsync(Guid companyId, IReadOnlyCollection<Guid> membershipIds, CancellationToken ct = default);
    Task<List<Membership>> GetActiveByCompanyAndRoleAsync(Guid companyId, Guid roleId, CancellationToken ct = default);
    Task<List<Membership>> GetActiveByCompanyAndDepartmentAsync(Guid companyId, Guid departmentId, CancellationToken ct = default);
    Task<Membership?> GetByIdAndCompanyAsync(Guid membershipId, Guid companyId, CancellationToken ct = default);
    Task<int> CountActiveByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task<int> CountActiveByCompanyAndRoleAsync(Guid companyId, Guid roleId, CancellationToken ct = default);
}
