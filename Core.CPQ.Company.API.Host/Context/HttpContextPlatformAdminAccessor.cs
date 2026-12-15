using System.Security.Claims;
using Core.CPQ.Auth.Contract.Claims;

namespace Core.CPQ.Company.API.Host.Context;

internal sealed class HttpContextPlatformAdminAccessor(IHttpContextAccessor http)
    : ICurrentPlatformAdminAccessor
{
    private ClaimsPrincipal? Principal => http.HttpContext?.User;

    public Guid? AccountId
    {
        get
        {
            var value = Principal?.FindFirst(CpqClaimTypes.SubjectIdClaim)?.Value;
            return Guid.TryParse(value, out var accountId) ? accountId : null;
        }
    }

    public string? Email => Principal?.FindFirst(CpqClaimTypes.EmailClaim)?.Value;

    public string? Fio => Principal?.FindFirst(CpqClaimTypes.NameClaim)?.Value;

    public bool IsPlatformAdmin => bool.TryParse(
        Principal?.FindFirst(CpqClaimTypes.IsSuperAdminClaim)?.Value,
        out var result) && result;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    private string[]? _platformPermissions;
    private IReadOnlySet<string>? _platformPermissionsSet;

    public IReadOnlyCollection<string> PlatformPermissions =>
        _platformPermissions ??= Principal?
                                     .FindAll(CpqClaimTypes.PermissionClaim)
                                     .Select(c => c.Value)
                                     .ToArray()
                                 ?? [];

    public IReadOnlySet<string> PlatformPermissionsSet =>
        _platformPermissionsSet ??= PlatformPermissions.ToHashSet();
}
