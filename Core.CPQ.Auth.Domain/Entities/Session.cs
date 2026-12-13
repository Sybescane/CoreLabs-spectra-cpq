using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Entities;

public class Session : Entity
{
    public Guid AccountId { get; set; }
    public Guid? ExternalIdentityId { get; set; }
    public Guid? MembershipId { get; set; }
    public SessionAudience Audience { get; set; } = SessionAudience.Customer;
    public required string RefreshToken { get; set; }
    public string? DeviceName { get; set; }
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}
