using Core.CPQ.Auth.Contract.Dto.Accounts;

namespace Core.CPQ.Auth.Contract.Services;

public interface IAccountService
{
    Task<AccountDto?> GetByIdAsync(Guid accountId, CancellationToken ct = default);
    Task<List<AccountDto>> GetByIdsAsync(IReadOnlyCollection<Guid> accountIds, CancellationToken ct = default);
    Task<AccountDto?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<AccountDto> UpdateProfileAsync(Guid accountId, string fio, string? phone, CancellationToken ct = default);
    Task<List<ExternalIdentityDto>> GetExternalIdentitiesAsync(Guid accountId, CancellationToken ct = default);
}
