namespace Core.CPQ.Auth.Contract.Dto.Accounts;

public sealed record ExternalIdentityDto(
    Guid Id,
    Guid AccountId,
    string ProviderType,
    string ProviderUserId,
    bool HasPassword,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastLogin);
