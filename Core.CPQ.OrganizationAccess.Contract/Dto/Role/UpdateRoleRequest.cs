namespace Core.CPQ.OrganizationAccess.Contract.Dto.Role;

public record UpdateRoleRequest(
    string Name, 
    string? Description, 
    List<string>? Permissions);
