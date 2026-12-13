using Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;

namespace Core.CPQ.OrganizationAccess.Contract.Services;

public interface IAdminMembershipBootstrapService
{
    Task<AdminMembershipBootstrapResult?> EnsurePlatformAdminResourcesAsync(CancellationToken ct = default);

    Task<AdminMembershipBootstrapResult?> EnsurePlatformAdminMembershipAsync(
        Guid accountId,
        string email,
        string fio,
        CancellationToken ct = default);
}
