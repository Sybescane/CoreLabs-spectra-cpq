namespace Core.CPQ.OrganizationAccess.Contract.Dto;

public class OrgStructResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public Guid? ParentId { get; set; }
}
