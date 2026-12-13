using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Entities;

public class Invitation : CompanyEntity, IAuditable
{
    public required string Email { get; set; } = null!;
    public required string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public required Guid RoleId { get; set; }
    public string RoleName { get; set; } = null!;
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = null!;
    public Guid? InvitedAccountId { get; set; }
    public bool Used { get; set; }
    public InvitationStatus Status { get; set; }
    public required Audit AuditInfo { get; set; }
}
