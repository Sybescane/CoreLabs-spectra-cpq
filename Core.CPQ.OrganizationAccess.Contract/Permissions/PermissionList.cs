using System.Reflection;

namespace Core.CPQ.OrganizationAccess.Contract.Permissions;

public static class PermissionList
{
    public const string MemberManagementId = "members.management";
    public const string RoleManagementId = "roles.management";
    public const string DepartmentManagementId = "departments.management";
    
    public static readonly Permission MemberManagement = new(
        MemberManagementId, 
        "Управление участниками", 
        "Участник с этой ролью может управлять участниками компании",
        PermissionCategory.Members);

    public static readonly Permission RoleManagement = new(
        RoleManagementId,
        "Управление ролями", 
        "Управление ролями описание",
        PermissionCategory.Role);

    public static readonly Permission DepartmentManagement = new(
        DepartmentManagementId,
        "Управление отделами", 
        "Управление отделами описание", 
        PermissionCategory.Department);

    public static HashSet<Permission> GetAllPermissions()
    {
        return PermissionsById.Values.ToHashSet();
    }
    
    private static readonly IReadOnlyDictionary<string, Permission> PermissionsById =
        typeof(PermissionList)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(Permission))
            .Select(f => (Permission)f.GetValue(null)!)
            .ToDictionary(p => p.Id, p => p);

    public static Permission? GetById(string permissionId)
    {
        return PermissionsById.TryGetValue(permissionId, out var permission)
            ? permission
            : null;
    }

    // Метод для получения только строковых значений
    public static HashSet<string> GetAllPermissionNames()
    {
        return GetAllPermissions().Select(p => p.Name).ToHashSet();
    }

    // Метод для получения только строковых значений
    public static HashSet<string> GetAllPermissionIds()
    {
        return GetAllPermissions().Select(p => p.Id).ToHashSet();
    }
}
