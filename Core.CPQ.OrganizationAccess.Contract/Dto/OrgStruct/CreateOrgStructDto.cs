namespace Core.CPQ.OrganizationAccess.Contract.Dto.OrgStruct;

public record CreateOrgStructDto(
    string Name,
    Guid? ParentId
);