namespace Core.CPQ.OrganizationAccess.Contract.Dto.Profile;

public class CurrentUserInfoResponse
{
    public required Guid MembershipId { get; set; }
    public Guid? AccountId { get; set; }
    public string Fio { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Phone { get; set; } = null!;
    public string? Position { get; set; } = null!;
    public bool IsSuperAdmin { get; set; }
    public CurrentUserRoleInfo Role { get; set; } = null!;
    public CurrentUserDepartmentInfo Department { get; set; } = null!;
    public CurrentUserCompanyInfo Company { get; set; } = null!;
}

public class CurrentUserRoleInfo()
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public CurrentUserRolePermission[] Permissions { get; set; } = [];
}

public class CurrentUserRolePermission()
{
    public required string Id { get; set; }
    public required string Name { get; set; }
}

public class CurrentUserDepartmentInfo()
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
}

public class CurrentUserCompanyInfo()
{
    public required Guid Id { get; set; }
    public required string Name { get; set;}
    public CurrentUserSystemFeature[] SystemFeatures { get; set; } = [];
}

public class CurrentUserSystemFeature()
{
    public required string Id { get; set; }
    public required string Name { get; set; }
}
