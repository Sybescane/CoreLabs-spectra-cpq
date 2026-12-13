namespace Core.CPQ.Auth.Contract.Dto.Accounts;

public sealed record AccountDto(
    Guid Id,
    string Email,
    string Fio,
    string? Phone,
    bool IsActive,
    bool IsPlatformAdmin,
    DateTime CreatedAt,
    DateTime? LastLogin);
