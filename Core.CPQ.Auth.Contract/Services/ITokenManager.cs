using System.Security.Claims;
using Core.CPQ.Auth.Contract.Enums;

namespace Core.CPQ.Auth.Contract.Services;

public interface ITokenManager
{
    Task<bool> ValidateRefreshToken(
        string refreshToken,
        TokenAudience audience = TokenAudience.Customer);

    string GenerateToken(
        IEnumerable<Claim> user,
        DateTime expiresAt,
        TokenAudience audience = TokenAudience.Customer);
}
