namespace Core.CPQ.Framework.Context;

public sealed record ActorContext(
    Guid AccountId,
    string? DisplayName,
    bool IsSuperAdmin,
    IReadOnlySet<string> Permissions,
    Guid? MembershipId = null,
    string? Email = null)
{
    public static ActorContext System(Guid accountId)
    {
        return new ActorContext(accountId, "system", true, new HashSet<string>(), null);
    }

    public bool HasPermission(string permissionId)
    {
        return Permissions.Contains(permissionId);
    }
}
