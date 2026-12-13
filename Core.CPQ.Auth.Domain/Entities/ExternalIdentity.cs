using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Entities;

public class ExternalIdentity : Entity
{
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;

    public ExternalIdentityProviderType ProviderType { get; set; }
    public required string ProviderUserId { get; set; }
    public string? PasswordHash { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }
}
