namespace Core.CPQ.Auth.Contract.Dto.Auth;

public sealed record AvailableMembershipDto(
    Guid MembershipId,
    Guid CompanyId,
    Guid RoleId,
    string? Position);
