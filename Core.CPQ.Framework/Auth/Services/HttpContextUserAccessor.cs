using System.Security.Claims;
using Core.CPQ.Auth.Contract.Claims;
using Core.CPQ.Framework.Auth.Abstractions;
using Microsoft.AspNetCore.Http;

namespace Core.CPQ.Framework.Auth.Services;

/// <summary>
/// Получает данные о пользователе из текущего HttpContext (Web‑API).
/// </summary>
public sealed class HttpContextUserAccessor(IHttpContextAccessor http) : ICurrentUserAccessor
{
    private ClaimsPrincipal? Principal => http.HttpContext?.User;
    private IReadOnlyCollection<string>? _permissions;

    public Guid? AccountId
    {
        get
        {
            var value = Principal?.FindFirst(CpqClaimTypes.AccountIdClaim)?.Value;
            return Guid.TryParse(value, out var accountId) ? accountId : null;
        }
    }

    public Guid? MembershipId
    {
        get
        {
            var value = Principal?.FindFirst(CpqClaimTypes.MembershipIdClaim)?.Value;
            return Guid.TryParse(value, out var membershipId) ? membershipId : null;
        }
    }

    public string? Email => Principal?.FindFirst(CpqClaimTypes.EmailClaim)?.Value;
    public string? Fio => Principal?.FindFirst(CpqClaimTypes.NameClaim)?.Value;
    public Guid? CompanyId
    {
        get
        {
            var value = Principal?.FindFirst(CpqClaimTypes.CompanyClaim)?.Value;
            if (value != null && Guid.TryParse(value, out Guid companyId))
            {
                return companyId;
            }
            return null;
        }
    }

    public string? Role => Principal?.FindFirst(CpqClaimTypes.RoleClaim)?.Value;
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    public IReadOnlyCollection<string> Permissions => _permissions ??= Principal?
                                                                          .FindAll(CpqClaimTypes.PermissionClaim)
                                                                          .Select(c => c.Value)
                                                                          .ToArray()
                                                                      ?? [];
}
