using Core.CPQ.Auth.Contract.Dto;
using Core.CPQ.Auth.Contract.Dto.Auth;

namespace Core.CPQ.Auth.Contract.Services;

/// <summary>
/// Сервис отвечающий за регистрацию/авторизацию/аутентификацию
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Метод для авторизации пользователя
    /// </summary>
    /// <param name="dto">Данные пользователя для аутентификации</param>
    /// <returns></returns>
    Task<LoginResult> LoginAsync(AuthUserDto dto, CancellationToken ct = default);

    Task<LoginPlatformAdminResult> LoginPlatformAdminAsync(
        AuthUserDto dto,
        CancellationToken ct = default);

    Task<SelectMembershipResult> SelectMembershipAsync(
        SelectMembershipRequest request,
        CancellationToken ct = default);

    /// <summary>
    /// Метод получения новых токенов
    /// </summary>
    /// <param name="refreshToken">refresh token</param>
    /// <returns></returns>
    Task<RefreshTokenResult> RefreshTokenAsync(RefreshTokenRequest refreshToken, CancellationToken ct = default);

    Task<RefreshTokenResult> RefreshPlatformAdminTokenAsync(
        RefreshTokenRequest refreshToken,
        CancellationToken ct = default);

    Task Logout(Guid accountId, CancellationToken ct = default);
}
