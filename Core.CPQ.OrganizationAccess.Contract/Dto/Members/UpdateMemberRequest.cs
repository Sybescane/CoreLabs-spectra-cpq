namespace Core.CPQ.OrganizationAccess.Contract.Dto.Members;

public sealed record UpdateMemberRequest(
    string Fio,
    string? Phone,
    string? Position,
    Guid RoleId,
    Guid DepartmentId);
