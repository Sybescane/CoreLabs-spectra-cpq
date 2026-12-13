namespace Core.CPQ.OrganizationAccess.Contract.Dto.OrgStruct;

public record UpdateOrgStructDto(
    Guid Id,
    string NewName
);