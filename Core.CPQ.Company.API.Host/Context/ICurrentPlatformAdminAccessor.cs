namespace Core.CPQ.Company.API.Host.Context;

public interface ICurrentPlatformAdminAccessor
{
    Guid? AccountId { get; }
    string? Email { get; }
    string? Fio { get; }
    bool IsPlatformAdmin { get; }
    bool IsAuthenticated { get; }
    IReadOnlyCollection<string> PlatformPermissions { get; }
    IReadOnlySet<string> PlatformPermissionsSet { get; }
}
