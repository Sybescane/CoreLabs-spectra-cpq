using Core.CPQ.Framework.Persistence;
using Core.CPQ.OrganizationAccess.Domain.Enums;

namespace Core.CPQ.OrganizationAccess.Domain.Entities;

public class Membership : CompanyEntity
{
    public Guid AccountId { get; set; }

    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public Guid DepartmentId { get; set; }
    public OrgUnit Department { get; set; } = null!;

    public string? Position { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
