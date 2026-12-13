using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;

namespace Core.CPQ.OrganizationAccess.Contract.Services;

public interface IMemberLookupService
{
    Task<MemberSearchCursorResponse> SearchAsync(
        RequestContext context,
        string? search,
        string? lastFio,
        Guid? lastMembershipId,
        int limit,
        CancellationToken ct);

    Task<MemberLookupDto> GetByIdAsync(CompanyContext company, Guid membershipId, CancellationToken ct);
}
