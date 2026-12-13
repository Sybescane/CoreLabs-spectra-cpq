namespace Core.CPQ.OrganizationAccess.Contract.Dto.Role;

public record CreateRoleRequest
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public List<string>? Permissions { get; init; }
}
