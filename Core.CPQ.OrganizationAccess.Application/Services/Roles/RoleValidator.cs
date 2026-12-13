using Core.CPQ.OrganizationAccess.Contract.Permissions;

namespace Core.CPQ.OrganizationAccess.Application.Services.Roles;

internal class RoleValidator
{
    internal static void ValidateRoleName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название роли не может быть пустым");
        }
        if (name.Trim().Length < 2)
        {
            throw new ArgumentException("Название роли должно содержать минимум 2 символа");
        }
        if (name.Length > 100)
        {
            throw new ArgumentException("Название роли слишком длинное (максимум 100 символов)");
        }
        if (name.Trim() != name)
        {
            throw new ArgumentException("Название роли не должно начинаться или заканчиваться пробелами");
        }
    }

    internal static void ValidatePermissions(List<string> permissions)
    {
        if (permissions == null)
        {
            return;
        }
        var allValidPermissions = PermissionList.GetAllPermissionIds().ToList();
        var invalidPermissions = permissions
            .Where(p => !allValidPermissions.Contains(p))
            .ToList();

        if (invalidPermissions.Count != 0)
        {
            throw new ArgumentException($"Неизвестные права доступа: {string.Join(", ", invalidPermissions)}");
        }
    }
}
