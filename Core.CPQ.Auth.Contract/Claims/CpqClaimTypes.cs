using System.Security.Claims;

namespace Core.CPQ.Auth.Contract.Claims;

public static class CpqClaimTypes
{
    public const string SubjectIdClaim = ClaimTypes.NameIdentifier;
    public const string AccountIdClaim = "accountId";
    public const string MembershipIdClaim = "membershipId";
    public const string ExternalIdentityIdClaim = "externalIdentityId";
    public const string AuthFlowClaim = "authFlow";
    public const string NameClaim = ClaimTypes.Name;
    public const string EmailClaim = ClaimTypes.Email;
    public const string RoleClaim = ClaimTypes.Role;
    public const string CompanyClaim = "companyId";
    public const string IsSuperAdminClaim = "isSuperAdmin";
    public const string PermissionClaim = "permission";
}
