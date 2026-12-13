namespace Core.CPQ.OrganizationAccess.Contract.Dto.OrgStruct;

public record MoveOrgStructDto(
    Guid Id,
    Guid NewParentId
);