using System.Security.Claims;
using Core.CPQ.Auth.Contract.Dto;
using Core.CPQ.Auth.Contract.Enums;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Auth.Services;
using Core.CPQ.OrganizationAccess.Contract.Dto.Memberships;
using Core.CPQ.OrganizationAccess.Contract.Dto.Role;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace Core.CPQ.Auth.Application.UnitTests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task RefreshTokenAsync_GeneratesAccessTokenWithLoginLifetime()
    {
        var account = new Account
        {
            Id = Guid.NewGuid(),
            Email = "user@example.com",
            NormalizedEmail = "USER@EXAMPLE.COM",
            Fio = "Test User",
            IsActive = true
        };

        var externalIdentity = new ExternalIdentity
        {
            Id = Guid.NewGuid(),
            AccountId = account.Id,
            ProviderType = ExternalIdentityProviderType.Local,
            ProviderUserId = account.NormalizedEmail,
            PasswordHash = "hash",
            IsActive = true
        };

        var membership = new MembershipDto(
            Guid.NewGuid(),
            account.Id,
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Manager",
            "Active",
            DateTime.UtcNow);

        var session = new Session
        {
            Id = Guid.NewGuid(),
            AccountId = account.Id,
            ExternalIdentityId = externalIdentity.Id,
            MembershipId = membership.Id,
            Audience = SessionAudience.Customer,
            RefreshToken = "refresh-token",
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        DateTime? generatedExpiresAt = null;

        var sessionRepository = new Mock<ISessionRepository>();
        sessionRepository
            .Setup(x => x.ByRefreshTokenAsync(session.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        var accountRepository = new Mock<IAccountRepository>();
        accountRepository
            .Setup(x => x.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        var externalIdentityRepository = new Mock<IExternalIdentityRepository>();
        externalIdentityRepository
            .Setup(x => x.GetByIdAsync(externalIdentity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(externalIdentity);

        var membershipService = new Mock<IMembershipService>();
        membershipService
            .Setup(x => x.GetByIdAsync(membership.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(membership);

        var roleService = new Mock<IRoleService>();
        roleService
            .Setup(x => x.GetRoleByIdAndCompanyAsync(membership.RoleId, membership.CompanyId))
            .ReturnsAsync(new RoleResponse
            {
                Id = membership.RoleId,
                CompanyId = membership.CompanyId,
                Name = "User",
                Permissions = ["orders.read"]
            });

        var tokenManager = new Mock<ITokenManager>();
        tokenManager
            .Setup(x => x.ValidateRefreshToken(session.RefreshToken, TokenAudience.Customer))
            .ReturnsAsync(true);
        tokenManager
            .Setup(x => x.GenerateToken(
                It.IsAny<IEnumerable<Claim>>(),
                It.IsAny<DateTime>(),
                TokenAudience.Customer))
            .Callback<IEnumerable<Claim>, DateTime, TokenAudience>(
                (_, expiresAt, _) => generatedExpiresAt = expiresAt)
            .Returns("access-token");

        var service = new AuthService(
            Mock.Of<IPasswordHasher<ExternalIdentity>>(),
            accountRepository.Object,
            externalIdentityRepository.Object,
            sessionRepository.Object,
            Mock.Of<IAuthUnitOfWork>(),
            roleService.Object,
            membershipService.Object,
            tokenManager.Object);

        var before = DateTime.UtcNow;
        var accessTokenResult = await service.RefreshTokenAsync(new RefreshTokenRequest { RefreshToken = session.RefreshToken });
        var after = DateTime.UtcNow;

        var accessToken = Assert.IsType<string>(accessTokenResult.Value);
        Assert.Equal("access-token", accessToken);
        Assert.NotNull(generatedExpiresAt);
        Assert.InRange(
            generatedExpiresAt.Value,
            before.AddMinutes(10).AddSeconds(-1),
            after.AddMinutes(10).AddSeconds(1));
    }
}
