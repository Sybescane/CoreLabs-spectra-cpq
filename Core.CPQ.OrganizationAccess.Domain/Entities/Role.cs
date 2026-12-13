using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.OrganizationAccess.Domain.Entities;

public class Role : CompanyEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public List<string> Permissions { get; set; } = [];
}
