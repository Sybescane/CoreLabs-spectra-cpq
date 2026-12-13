using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.OrganizationAccess.Domain.Entities;

public class OrgUnit : CompanyEntity
{
    public required string Name { get; set; }
    public Guid? ParentId { get; set; }
}
