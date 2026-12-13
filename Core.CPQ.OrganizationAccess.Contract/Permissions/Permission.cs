using System.Runtime.Serialization;

namespace Core.CPQ.OrganizationAccess.Contract.Permissions;
public class Permission
{
    public string Id { get; }
    public string Name { get; }
    public string Description { get; }

    public PermissionCategory? Category { get; }

    public Permission(string id,string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    public Permission(
        string id,
        string name, 
        string description, 
        PermissionCategory group)
    {
        Id = id;
        Name = name;
        Description = description;
        Category = group;
    }
}

public enum PermissionCategory
{
    [EnumMember(Value = "Участники")]
    Members,

    [EnumMember(Value = "Роли")]
    Role,

    [EnumMember(Value = "Организация")]
    Department,
}
