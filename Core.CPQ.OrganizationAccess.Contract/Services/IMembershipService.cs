using Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;

namespace Core.CPQ.OrganizationAccess.Contract.Services;

public interface IMembershipService
{
    Task<MembershipDto?> GetByIdAsync(Guid membershipId, CancellationToken ct = default);
    Task<MembershipDto?> GetByAccountAndCompanyAsync(Guid accountId, Guid companyId, CancellationToken ct = default);
    Task<List<MembershipDto>> GetByAccountAsync(Guid accountId, CancellationToken ct = default);
    Task<List<MembershipDto>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task<int> CountActiveByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task<MembershipDto> CreateFromInvitationAsync(
        Guid accountId,
        Guid companyId,
        Guid roleId,
        Guid departmentId,
        string? position,
        CancellationToken ct = default);
}
