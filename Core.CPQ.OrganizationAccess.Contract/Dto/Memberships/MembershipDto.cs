namespace Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;

public sealed record MembershipDto(
    Guid Id,
    Guid AccountId,
    Guid CompanyId,
    Guid RoleId,
    Guid DepartmentId,
    string? Position,
    string Status,
    DateTime CreatedAt);
