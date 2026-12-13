namespace Core.CPQ.OrganizationAccess.Contract.Dto.Role;

public class RoleResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = [];
}

