using Core.CPQ.Auth.Contract.Dto.Accounts;

namespace Core.CPQ.Auth.Contract.Services;

public interface IAccountProvisioningService
{
    Task<AccountDto> EnsureLocalAccountAsync(
        string email,
        string fio,
        string password,
        bool isPlatformAdmin,
        string? phone = null,
        CancellationToken ct = default);
}
