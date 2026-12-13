using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;

namespace Core.CPQ.OrganizationAccess.Contract.Services;

public interface IMembershipDirectoryService
{
    Task<MemberDto?> GetByIdAsync(Guid membershipId, CancellationToken ct = default);
    Task<MemberDto?> GetByIdAsync(CompanyContext company, Guid membershipId, CancellationToken ct = default);
    Task<bool> CanAssignAsync(RequestContext context, Guid membershipId, CancellationToken ct = default);
    Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
        CompanyContext company,
        IReadOnlyCollection<Guid> membershipIds,
        CancellationToken ct = default);
}
