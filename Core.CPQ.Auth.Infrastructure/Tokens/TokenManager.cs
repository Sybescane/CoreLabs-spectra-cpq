using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core.CPQ.Auth.Contract.Config;
using Core.CPQ.Auth.Contract.Enums;
using Core.CPQ.Auth.Contract.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Core.CPQ.Auth.Infrastructure.Tokens;

public class TokenManager(IOptions<JwtConfiguration> jwtConfiguration) : ITokenManager
{
    private readonly JwtConfiguration _jwtConfiguration = jwtConfiguration.Value;
    private readonly SymmetricSecurityKey _securityKey = new(Encoding.ASCII.GetBytes(jwtConfiguration.Value.Key));
    private readonly JwtSecurityTokenHandler _tokenHandler = new();

    /// <summary>
    /// Метод проверки refresh токена
    /// </summary>
    /// <param name="refreshToken">токен</param>
    /// <returns></returns>
    public async Task<bool> ValidateRefreshToken(
        string refreshToken,
        TokenAudience audience = TokenAudience.Customer)
    {
        try
        {
            var validRes = await _tokenHandler.ValidateTokenAsync(refreshToken, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = _securityKey,
                ValidateIssuer = true,
                ValidIssuer = _jwtConfiguration.Issuer,
                ValidateAudience = true,
                ValidAudience = GetAudience(audience),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            });

            return validRes.IsValid;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Метод генерации токена
    /// </summary>
    /// <param name="claims">клеймы</param>
    /// <param name="expiresAt">Срок действия токена</param>
    /// <returns></returns>
    /// <summary>
    /// Метод генерации токена на основе claims
    /// </summary>
    public string GenerateToken(
        IEnumerable<Claim> claims,
        DateTime expiresAt,
        TokenAudience audience = TokenAudience.Customer)
    {
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _jwtConfiguration.Issuer,
            Audience = GetAudience(audience),
            SigningCredentials = new SigningCredentials(
                _securityKey,
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = _tokenHandler.CreateToken(tokenDescriptor);
        return _tokenHandler.WriteToken(token);
    }

    private string GetAudience(TokenAudience audience)
    {
        return audience switch
        {
            TokenAudience.Admin => _jwtConfiguration.GetAdminAudience(),
            _ => _jwtConfiguration.GetCustomerAudience()
        };
    }
}
