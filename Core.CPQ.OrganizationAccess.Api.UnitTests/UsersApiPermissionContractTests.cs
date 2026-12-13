using System.Reflection;
using Core.CPQ.Framework.Api.ActionFilters;
using Core.CPQ.OrganizationAccess.Api.Controllers.Members;
using Core.CPQ.OrganizationAccess.Api.Controllers.OrgStructures;
using Core.CPQ.OrganizationAccess.Api.Controllers.Profile;
using Core.CPQ.OrganizationAccess.Api.Controllers.Roles;
using Core.CPQ.OrganizationAccess.Contract.Permissions;

namespace Core.CPQ.OrganizationAccess.Api.UnitTests;

public sealed class UsersApiPermissionContractTests
{
    [Fact]
    public void RolesController_requires_role_management_permission()
    {
        AssertPermission(
            typeof(RolesController).GetCustomAttribute<RequirePermissionAttribute>(),
            PermissionList.RoleManagementId);
    }

    [Theory]
    [InlineData(nameof(MembersController.GetMembers))]
    [InlineData(nameof(MembersController.GetMember))]
    [InlineData(nameof(MembersController.GetMembersByDepartment))]
    [InlineData(nameof(MembersController.GetMembersByRole))]
    [InlineData(nameof(MembersController.UpdateMember))]
    public void Members_management_actions_require_user_management_permission(string methodName)
    {
        var method = GetMethod(typeof(MembersController), methodName);

        AssertPermission(
            method.GetCustomAttribute<RequirePermissionAttribute>(),
            PermissionList.MemberManagementId);
    }

    [Fact]
    public void Current_user_info_does_not_require_user_management_permission()
    {
        var method = GetMethod(typeof(ProfileController), nameof(ProfileController.GetCurrent));

        Assert.Null(method.GetCustomAttribute<RequirePermissionAttribute>());
    }

    [Theory]
    [InlineData(nameof(OrgStructController.Create))]
    [InlineData(nameof(OrgStructController.Delete))]
    [InlineData(nameof(OrgStructController.Move))]
    [InlineData(nameof(OrgStructController.Rename))]
    public void Org_structure_write_actions_require_department_management_permission(string methodName)
    {
        var method = GetMethod(typeof(OrgStructController), methodName);

        AssertPermission(
            method.GetCustomAttribute<RequirePermissionAttribute>(),
            PermissionList.DepartmentManagementId);
    }

    private static MethodInfo GetMethod(Type controllerType, string methodName)
    {
        return controllerType.GetMethod(methodName)
               ?? throw new InvalidOperationException(
                   $"Method {controllerType.Name}.{methodName} was not found.");
    }

    private static void AssertPermission(
        RequirePermissionAttribute? attribute,
        string expectedPermissionId)
    {
        Assert.NotNull(attribute);
        Assert.Equal(expectedPermissionId, attribute.PermissionId);
    }
}
