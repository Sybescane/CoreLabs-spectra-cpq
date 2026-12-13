using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Entities;

public class PasswordResetAttempt : Entity
{
    public required Guid AccountId { get; init; }
    public required string Token { get; init; }
    public required DateTime ExpiresAt { get; init; }
    public bool IsUsed { get; set; }
}
