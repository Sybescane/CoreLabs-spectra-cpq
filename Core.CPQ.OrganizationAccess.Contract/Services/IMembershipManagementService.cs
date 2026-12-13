using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;

namespace Core.CPQ.OrganizationAccess.Contract.Services;

public interface IMembershipManagementService
{
    Task<int> CountByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task UpdateMemberInfoAsync(CompanyContext company, Guid memberId, UpdateMemberRequest request);
}
