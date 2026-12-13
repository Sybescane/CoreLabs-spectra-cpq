using Core.CPQ.Auth.Contract.Dto.Accounts;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Auth.Domain.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Core.CPQ.Auth.Services.Accounts;

internal sealed class AccountService(
    IAccountRepository accountRepository,
    IExternalIdentityRepository externalIdentityRepository,
    IPasswordHasher<ExternalIdentity> passwordHasher,
    IAuthUnitOfWork unitOfWork)
    : IAccountService, IAccountProvisioningService
{
    public async Task<AccountDto?> GetByIdAsync(Guid accountId, CancellationToken ct = default)
    {
        var account = await accountRepository.GetByIdAsync(accountId, ct);
        return account is null ? null : ToDto(account);
    }

    public async Task<List<AccountDto>> GetByIdsAsync(
        IReadOnlyCollection<Guid> accountIds,
        CancellationToken ct = default)
    {
        if (accountIds.Count == 0)
            return [];

        var ids = accountIds
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();

        if (ids.Length == 0)
            return [];

        var accounts = await accountRepository.FindAsync(x => ids.Contains(x.Id), ct);
        return accounts.Select(ToDto).ToList();
    }

    public async Task<AccountDto?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var account = await accountRepository.ByNormalizedEmailAsync(NormalizeEmail(email), ct);
        return account is null ? null : ToDto(account);
    }

    public async Task<List<ExternalIdentityDto>> GetExternalIdentitiesAsync(
        Guid accountId,
        CancellationToken ct = default)
    {
        var externalIdentities = await externalIdentityRepository.GetByAccountAsync(accountId, ct);
        return externalIdentities.Select(ToDto).ToList();
    }

    public async Task<AccountDto> UpdateProfileAsync(
        Guid accountId,
        string fio,
        string? phone,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fio))
            throw new ArgumentException("Fio is required.", nameof(fio));

        var account = await accountRepository.GetByIdAsync(accountId, ct)
                      ?? throw new InvalidOperationException($"Account '{accountId}' not found");

        account.Fio = fio.Trim();
        account.Phone = NormalizePhone(phone);
        accountRepository.Update(account);
        await unitOfWork.SaveChangesAsync(ct);

        return ToDto(account);
    }

    public async Task<AccountDto> EnsureLocalAccountAsync(
        string email,
        string fio,
        string password,
        bool isPlatformAdmin,
        string? phone = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        if (string.IsNullOrWhiteSpace(fio))
            throw new ArgumentException("Fio is required.", nameof(fio));

        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password is required.", nameof(password));

        var normalizedEmail = NormalizeEmail(email);
        var account = await accountRepository.ByNormalizedEmailAsync(normalizedEmail, ct);

        if (account is null)
        {
            account = new Account
            {
                Id = Guid.NewGuid(),
                Email = normalizedEmail.ToLowerInvariant(),
                NormalizedEmail = normalizedEmail,
                Fio = fio.Trim(),
                Phone = NormalizePhone(phone),
                IsActive = true,
                IsPlatformAdmin = isPlatformAdmin,
                CreatedAt = DateTime.UtcNow
            };

            await accountRepository.AddAsync(account, ct);
        }
        else
        {
            account.Fio = fio.Trim();
            account.Phone = NormalizePhone(phone) ?? account.Phone;
            account.IsActive = true;
            account.IsPlatformAdmin = account.IsPlatformAdmin || isPlatformAdmin;
            accountRepository.Update(account);
        }

        await EnsureLocalExternalIdentityAsync(account.Id, normalizedEmail, password, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ToDto(account);
    }

    private async Task EnsureLocalExternalIdentityAsync(
        Guid accountId,
        string normalizedEmail,
        string password,
        CancellationToken ct)
    {
        var existingLocalIdentity = await externalIdentityRepository.ByProviderAsync(
            ExternalIdentityProviderType.Local,
            normalizedEmail,
            ct);

        if (existingLocalIdentity is not null)
            return;

        var externalIdentity = new ExternalIdentity
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            ProviderType = ExternalIdentityProviderType.Local,
            ProviderUserId = normalizedEmail,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        externalIdentity.PasswordHash = passwordHasher.HashPassword(externalIdentity, password);
        await externalIdentityRepository.AddAsync(externalIdentity, ct);
    }

    private static AccountDto ToDto(Account account)
    {
        return new AccountDto(
            account.Id,
            account.Email,
            account.Fio,
            account.Phone,
            account.IsActive,
            account.IsPlatformAdmin,
            account.CreatedAt,
            account.LastLogin);
    }

    private static ExternalIdentityDto ToDto(ExternalIdentity externalIdentity)
    {
        return new ExternalIdentityDto(
            externalIdentity.Id,
            externalIdentity.AccountId,
            externalIdentity.ProviderType.ToString(),
            externalIdentity.ProviderUserId,
            !string.IsNullOrWhiteSpace(externalIdentity.PasswordHash),
            externalIdentity.IsActive,
            externalIdentity.CreatedAt,
            externalIdentity.LastLogin);
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToUpperInvariant();
    }

    private static string? NormalizePhone(string? phone)
    {
        return string.IsNullOrWhiteSpace(phone)
            ? null
            : phone.Trim();
    }
}
