using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Entities;

public class Account : Entity
{
    public required string Email { get; set; }
    public required string NormalizedEmail { get; set; }
    public required string Fio { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsPlatformAdmin { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }

    public List<ExternalIdentity> ExternalIdentities { get; set; } = [];
}
