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

    /// <summary>
    /// Метод проверки refresh токена
    /// </summary>
    /// <param name="refreshToken">токен</param>
    /// <returns></returns>
    public async Task<bool> ValidateRefreshToken(
        string refreshToken,
        TokenAudience audience = TokenAudience.Customer)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtConfiguration.Key);

        try
        {
            var validRes = await tokenHandler.ValidateTokenAsync(refreshToken, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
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
        var tokenHandler = new JwtSecurityTokenHandler();
        var keyBytes = Encoding.ASCII.GetBytes(_jwtConfiguration.Key);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            Issuer = _jwtConfiguration.Issuer,
            Audience = GetAudience(audience),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(keyBytes),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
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
