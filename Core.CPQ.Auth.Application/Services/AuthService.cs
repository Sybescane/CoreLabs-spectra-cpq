using System.Security.Claims;
using Core.CPQ.Auth.Contract.Claims;
using Core.CPQ.Auth.Contract.Dto;
using Core.CPQ.Auth.Contract.Dto.Auth;
using Core.CPQ.Auth.Contract.Enums;
using Core.CPQ.Auth.Contract.Errors;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Dto.Role;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.AspNetCore.Identity;

namespace Core.CPQ.Auth.Services;

public class AuthService(
    IPasswordHasher<ExternalIdentity> passwordHasher,
    IAccountRepository accountRepository,
    IExternalIdentityRepository externalIdentityRepository,
    ISessionRepository sessionRepository,
    IAuthUnitOfWork unitOfWork,
    IRoleService roleService,
    IMembershipService membershipService,
    ITokenManager tokenManager)
    : IAuthService
{
    private const string MembershipSelectionFlow = "membership_selection";
    private static readonly TimeSpan AccessTokenLifetime = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);
    private static readonly TimeSpan MembershipSelectionTokenLifetime = TimeSpan.FromMinutes(5);

    public async Task<LoginResult> LoginAsync(AuthUserDto dto, CancellationToken ct = default)
    {
        var authResult = await AuthenticateLocalAccountAsync(dto.Email, dto.Password, ct);
        if (authResult.Value is not AuthenticatedLocalAccount authenticated)
            return new InvalidCredentialsError();

        var (account, externalIdentity) = authenticated;

        if (account.IsPlatformAdmin)
            return new PlatformAdminCustomerLoginError();

        var memberships = await GetActiveMembershipsAsync(account.Id, ct);
        if (memberships.Count == 0)
            return new NoActiveMembershipsError();

        if (memberships.Count == 1)
        {
            var tokenPair = await IssueCustomerTokenPairAsync(
                account,
                externalIdentity,
                memberships[0],
                dto.DeviceName,
                dto.UserAgent,
                dto.IpAddress,
                ct);

            return new LoginResponse
            {
                RequiresMembershipSelection = false,
                Tokens = tokenPair
            };
        }

        var selectionToken = await IssueMembershipSelectionTokenAsync(
            account,
            externalIdentity,
            dto.DeviceName,
            dto.UserAgent,
            dto.IpAddress,
            ct);

        return new LoginResponse
        {
            RequiresMembershipSelection = true,
            SelectionToken = selectionToken,
            Memberships = memberships.Select(ToAvailableMembershipDto).ToArray()
        };
    }

    public async Task<SelectMembershipResult> SelectMembershipAsync(
        SelectMembershipRequest request,
        CancellationToken ct = default)
    {
        var session = await sessionRepository.ByRefreshTokenAsync(request.SelectionToken, ct);
        if (session is null
            || session.RevokedAt is not null
            || session.ExpiresAt <= DateTime.UtcNow
            || session.Audience != SessionAudience.Customer
            || session.MembershipId is not null
            || session.ExternalIdentityId is null
            || !await tokenManager.ValidateRefreshToken(request.SelectionToken, TokenAudience.Customer))
        {
            return new InvalidMembershipSelectionTokenError();
        }

        var account = await accountRepository.GetByIdAsync(session.AccountId, ct);
        var externalIdentity = await externalIdentityRepository.GetByIdAsync(session.ExternalIdentityId.Value, ct);
        if (account is null || externalIdentity is null || !account.IsActive || !externalIdentity.IsActive)
            return new InvalidMembershipSelectionTokenError();

        var membership = await membershipService.GetByIdAsync(request.MembershipId, ct);
        if (!IsActiveMembershipForAccount(membership, account.Id))
            return new MembershipUnavailableError();

        session.RevokedAt = DateTime.UtcNow;
        sessionRepository.Update(session);

        var tokenPair = await IssueCustomerTokenPairAsync(
            account,
            externalIdentity,
            membership!,
            request.DeviceName ?? session.DeviceName,
            request.UserAgent ?? session.UserAgent,
            request.IpAddress ?? session.IpAddress,
            ct);

        return tokenPair;
    }

    public async Task<LoginPlatformAdminResult> LoginPlatformAdminAsync(
        AuthUserDto dto,
        CancellationToken ct = default)
    {
        var authResult = await AuthenticateLocalAccountAsync(dto.Email, dto.Password, ct);
        if (authResult.Value is not AuthenticatedLocalAccount authenticated)
            return new InvalidCredentialsError();

        var (account, externalIdentity) = authenticated;

        if (!account.IsPlatformAdmin)
            return new CustomerPlatformAdminLoginError();

        var tokenPair = await IssuePlatformAdminTokenPairAsync(
            account,
            externalIdentity,
            dto.DeviceName,
            dto.UserAgent,
            dto.IpAddress,
            ct);

        return tokenPair;
    }

    public async Task<RefreshTokenResult> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        return await RefreshTokenInternalAsync(request, TokenAudience.Customer, ct);
    }

    public async Task<RefreshTokenResult> RefreshPlatformAdminTokenAsync(
        RefreshTokenRequest request,
        CancellationToken ct = default)
    {
        return await RefreshTokenInternalAsync(request, TokenAudience.Admin, ct);
    }

    public async Task Logout(Guid accountId, CancellationToken ct = default)
    {
        await sessionRepository.RevokeByAccountIdAsync(accountId, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<RefreshTokenResult> RefreshTokenInternalAsync(
        RefreshTokenRequest request,
        TokenAudience audience,
        CancellationToken ct)
    {
        var session = await sessionRepository.ByRefreshTokenAsync(request.RefreshToken, ct);

        if (session is null
            || session.RevokedAt is not null
            || session.ExpiresAt <= DateTime.UtcNow
            || session.Audience != ToSessionAudience(audience)
            || !await tokenManager.ValidateRefreshToken(request.RefreshToken, audience))
        {
            return new InvalidCredentialsError();
        }

        var account = await accountRepository.GetByIdAsync(session.AccountId, ct);
        var externalIdentity = session.ExternalIdentityId.HasValue
            ? await externalIdentityRepository.GetByIdAsync(session.ExternalIdentityId.Value, ct)
            : null;

        if (account is null || !account.IsActive || externalIdentity is null || !externalIdentity.IsActive)
            return new InvalidCredentialsError();

        if (audience == TokenAudience.Admin)
        {
            if (!account.IsPlatformAdmin || session.MembershipId is not null)
                return new InvalidCredentialsError();

            return tokenManager.GenerateToken(
                BuildPlatformAdminClaims(account, externalIdentity),
                DateTime.UtcNow.Add(AccessTokenLifetime),
                TokenAudience.Admin);
        }

        if (session.MembershipId is null)
            return new MembershipContextRequiredError();

        var membership = await membershipService.GetByIdAsync(session.MembershipId.Value, ct);
        if (!IsActiveMembershipForAccount(membership, account.Id))
            return new MembershipContextInvalidError();

        var role = await ResolveRoleAsync(membership!.RoleId, membership.CompanyId);

        return tokenManager.GenerateToken(
            BuildCustomerClaims(account, externalIdentity, membership, role),
            DateTime.UtcNow.Add(AccessTokenLifetime),
            TokenAudience.Customer);
    }

    private async Task<AuthenticateLocalAccountResult> AuthenticateLocalAccountAsync(
        string email,
        string password,
        CancellationToken ct)
    {
        var normalizedEmail = NormalizeEmail(email);
        var account = await accountRepository.ByNormalizedEmailAsync(normalizedEmail, ct);
        var externalIdentity = await externalIdentityRepository.ByProviderAsync(
            ExternalIdentityProviderType.Local,
            normalizedEmail,
            ct);

        if (account is null
            || externalIdentity is null
            || externalIdentity.AccountId != account.Id
            || !account.IsActive
            || !externalIdentity.IsActive
            || string.IsNullOrWhiteSpace(externalIdentity.PasswordHash)
            || passwordHasher.VerifyHashedPassword(externalIdentity, externalIdentity.PasswordHash, password)
            != PasswordVerificationResult.Success)
        {
            return new InvalidCredentialsError();
        }

        return new AuthenticatedLocalAccount(account, externalIdentity);
    }

    private async Task<List<MembershipDto>> GetActiveMembershipsAsync(Guid accountId, CancellationToken ct)
    {
        var memberships = await membershipService.GetByAccountAsync(accountId, ct);
        return memberships
            .Where(x => IsActiveMembershipForAccount(x, accountId))
            .OrderBy(x => x.CompanyId)
            .ToList();
    }

    private async Task<TokenPairDto> IssueCustomerTokenPairAsync(
        Account account,
        ExternalIdentity externalIdentity,
        MembershipDto membership,
        string? deviceName,
        string? userAgent,
        string? ipAddress,
        CancellationToken ct)
    {
        var role = await ResolveRoleAsync(membership.RoleId, membership.CompanyId);
        var claims = BuildCustomerClaims(account, externalIdentity, membership, role);
        return await IssueTokenPairAsync(
            account,
            externalIdentity,
            membership.Id,
            TokenAudience.Customer,
            claims,
            deviceName,
            userAgent,
            ipAddress,
            ct);
    }

    private async Task<TokenPairDto> IssuePlatformAdminTokenPairAsync(
        Account account,
        ExternalIdentity externalIdentity,
        string? deviceName,
        string? userAgent,
        string? ipAddress,
        CancellationToken ct)
    {
        var claims = BuildPlatformAdminClaims(account, externalIdentity);
        return await IssueTokenPairAsync(
            account,
            externalIdentity,
            null,
            TokenAudience.Admin,
            claims,
            deviceName,
            userAgent,
            ipAddress,
            ct);
    }

    private async Task<TokenPairDto> IssueTokenPairAsync(
        Account account,
        ExternalIdentity externalIdentity,
        Guid? membershipId,
        TokenAudience audience,
        List<Claim> claims,
        string? deviceName,
        string? userAgent,
        string? ipAddress,
        CancellationToken ct)
    {
        var accessToken = tokenManager.GenerateToken(
            claims,
            DateTime.UtcNow.Add(AccessTokenLifetime),
            audience);

        var refreshTokenExpiresAt = DateTime.UtcNow.Add(RefreshTokenLifetime);
        var refreshToken = tokenManager.GenerateToken(claims, refreshTokenExpiresAt, audience);

        await AddSessionAsync(
            account,
            externalIdentity,
            membershipId,
            audience,
            refreshToken,
            refreshTokenExpiresAt,
            deviceName,
            userAgent,
            ipAddress,
            ct);

        account.LastLogin = DateTime.UtcNow;
        externalIdentity.LastLogin = account.LastLogin;
        accountRepository.Update(account);
        externalIdentityRepository.Update(externalIdentity);
        await unitOfWork.SaveChangesAsync(ct);

        return new TokenPairDto(accessToken, refreshToken);
    }

    private async Task<string> IssueMembershipSelectionTokenAsync(
        Account account,
        ExternalIdentity externalIdentity,
        string? deviceName,
        string? userAgent,
        string? ipAddress,
        CancellationToken ct)
    {
        var claims = BuildSelectionClaims(account, externalIdentity);
        var expiresAt = DateTime.UtcNow.Add(MembershipSelectionTokenLifetime);
        var selectionToken = tokenManager.GenerateToken(claims, expiresAt, TokenAudience.Customer);

        await AddSessionAsync(
            account,
            externalIdentity,
            null,
            TokenAudience.Customer,
            selectionToken,
            expiresAt,
            deviceName,
            userAgent,
            ipAddress,
            ct);

        await unitOfWork.SaveChangesAsync(ct);
        return selectionToken;
    }

    private async Task AddSessionAsync(
        Account account,
        ExternalIdentity externalIdentity,
        Guid? membershipId,
        TokenAudience audience,
        string refreshToken,
        DateTime expiresAt,
        string? deviceName,
        string? userAgent,
        string? ipAddress,
        CancellationToken ct)
    {
        await sessionRepository.AddAsync(
            new Session
            {
                Id = Guid.NewGuid(),
                AccountId = account.Id,
                ExternalIdentityId = externalIdentity.Id,
                MembershipId = membershipId,
                Audience = ToSessionAudience(audience),
                RefreshToken = refreshToken,
                DeviceName = deviceName,
                UserAgent = userAgent,
                IpAddress = ipAddress,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt
            },
            ct);
    }

    private async Task<RoleResponse> ResolveRoleAsync(Guid roleId, Guid companyId)
    {
        var role = await roleService.GetRoleByIdAndCompanyAsync(roleId, companyId);
        return role ?? throw new Exception("User role is invalid");
    }

    private static List<Claim> BuildCustomerClaims(
        Account account,
        ExternalIdentity externalIdentity,
        MembershipDto membership,
        RoleResponse role)
    {
        var subjectId = membership.Id;
        var claims = new List<Claim>
        {
            new(CpqClaimTypes.SubjectIdClaim, subjectId.ToString()),
            new(CpqClaimTypes.AccountIdClaim, account.Id.ToString()),
            new(CpqClaimTypes.MembershipIdClaim, membership.Id.ToString()),
            new(CpqClaimTypes.ExternalIdentityIdClaim, externalIdentity.Id.ToString()),
            new(CpqClaimTypes.NameClaim, account.Fio),
            new(CpqClaimTypes.EmailClaim, account.Email),
            new(CpqClaimTypes.RoleClaim, role.Name),
            new(CpqClaimTypes.CompanyClaim, membership.CompanyId.ToString()),
            new(CpqClaimTypes.IsSuperAdminClaim, false.ToString())
        };

        claims.AddRange(role.Permissions.Select(permission => new Claim(CpqClaimTypes.PermissionClaim, permission)));
        return claims;
    }

    private static List<Claim> BuildPlatformAdminClaims(Account account, ExternalIdentity externalIdentity)
    {
        return
        [
            new(CpqClaimTypes.SubjectIdClaim, account.Id.ToString()),
            new(CpqClaimTypes.AccountIdClaim, account.Id.ToString()),
            new(CpqClaimTypes.ExternalIdentityIdClaim, externalIdentity.Id.ToString()),
            new(CpqClaimTypes.NameClaim, account.Fio),
            new(CpqClaimTypes.EmailClaim, account.Email),
            new(CpqClaimTypes.RoleClaim, "PlatformAdmin"),
            new(CpqClaimTypes.IsSuperAdminClaim, true.ToString()),
            new(CpqClaimTypes.PermissionClaim, "platform.admin")
        ];
    }

    private static List<Claim> BuildSelectionClaims(Account account, ExternalIdentity externalIdentity)
    {
        return
        [
            new(CpqClaimTypes.SubjectIdClaim, account.Id.ToString()),
            new(CpqClaimTypes.AccountIdClaim, account.Id.ToString()),
            new(CpqClaimTypes.ExternalIdentityIdClaim, externalIdentity.Id.ToString()),
            new(CpqClaimTypes.AuthFlowClaim, MembershipSelectionFlow),
            new(CpqClaimTypes.NameClaim, account.Fio),
            new(CpqClaimTypes.EmailClaim, account.Email),
            new(CpqClaimTypes.IsSuperAdminClaim, false.ToString())
        ];
    }

    private static AvailableMembershipDto ToAvailableMembershipDto(MembershipDto membership)
    {
        return new AvailableMembershipDto(
            membership.Id,
            membership.CompanyId,
            membership.RoleId,
            membership.Position);
    }

    private static bool IsActiveMembershipForAccount(MembershipDto? membership, Guid accountId)
    {
        return membership is not null
               && membership.AccountId == accountId
               && string.Equals(membership.Status, "Active", StringComparison.OrdinalIgnoreCase);
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToUpperInvariant();
    }

    private static SessionAudience ToSessionAudience(TokenAudience audience)
    {
        return audience switch
        {
            TokenAudience.Admin => SessionAudience.Admin,
            _ => SessionAudience.Customer
        };
    }
}

internal sealed record AuthenticatedLocalAccount(Account Account, ExternalIdentity ExternalIdentity);

internal union AuthenticateLocalAccountResult(AuthenticatedLocalAccount, InvalidCredentialsError);
