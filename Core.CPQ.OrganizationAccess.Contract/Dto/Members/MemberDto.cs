namespace Core.CPQ.OrganizationAccess.Contract.Dto.Members;

public class MemberDto
{
    public Guid Id { get; set; }
    public Guid MembershipId { get; set; }
    public Guid AccountId { get; set; }
    public Guid CompanyId { get; set; }
    public string Fio { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Position { get; set; }
    public string Status { get; set; } = null!;
    public RoleInfo Role { get; set; } = null!;
    public DepartmentInfo Department { get; set; } = null!;
}

public record RoleInfo
{
    public required Guid Id { get; set; }
    public string Name { get; set; } = null!;
}

public record DepartmentInfo
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
}
