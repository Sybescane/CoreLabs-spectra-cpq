namespace Core.CPQ.Framework.Auth.Claim;

[Obsolete("Use Core.CPQ.Auth.Application.Contract.Claims.CpqClaimTypes from the Auth contract.")]
public static class CpqClaimTypes
{
    public const string AccountIdClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.AccountIdClaim;
    public const string MembershipIdClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.MembershipIdClaim;
    public const string ExternalIdentityIdClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.ExternalIdentityIdClaim;
    public const string AuthFlowClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.AuthFlowClaim;
    public const string NameClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.NameClaim;
    public const string EmailClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.EmailClaim;
    public const string RoleClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.RoleClaim;
    public const string CompanyClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.CompanyClaim;
    public const string IsSuperAdminClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.IsSuperAdminClaim;
    public const string PermissionClaim = Core.CPQ.Auth.Contract.Claims.CpqClaimTypes.PermissionClaim;
}
