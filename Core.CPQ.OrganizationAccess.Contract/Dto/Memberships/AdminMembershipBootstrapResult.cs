namespace Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;

public sealed record AdminMembershipBootstrapResult(
    Guid CompanyId,
    Guid RoleId,
    Guid DepartmentId,
    Guid? MembershipId);
