using Core.CPQ.Auth.Contract.Dto.PasswordResets;
using Core.CPQ.Auth.Contract.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.Auth.Api.Controllers.Auth;

[ApiController]
[Route("api/v1/password-reset")]
[AllowAnonymous] // Восстановление пароля доступно без авторизации
public class PasswordResetController : ControllerBase
{
    private readonly IPasswordResetService _passwordResetService;

    public PasswordResetController(IPasswordResetService passwordResetService)
    {
        _passwordResetService = passwordResetService;
    }

    /// <summary>
    /// Запрос на восстановление пароля (отправка письма)
    /// </summary>
    [HttpPost("forgot")]
    public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        try
        {
            await _passwordResetService.ForgotPasswordAsync(request, ct);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        
        return Ok(new
        {
            Message = "Если указанный email существует в системе, на него отправлено письмо с инструкцией по восстановлению пароля."
        });
    }

    /// <summary>
    /// Установка нового пароля по токену
    /// </summary>
    [HttpPost("reset")]
    public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        try
        {
            await _passwordResetService.ResetPasswordAsync(request, ct);
            return Ok(new { Message = "Пароль успешно изменен." });
        }
        catch (Exception ex)
        {
            // Сюда попадут ошибки типа "Токен устарел" или "Пользователь не найден"
            return BadRequest(new { Message = ex.Message });
        }
    }
    
    /// <summary>
    /// Проверка валидности токена
    /// </summary>
    [HttpGet("validate")]
    public async Task<ActionResult> ValidateToken([FromQuery] string token, CancellationToken ct)
    {
        try
        {
            var isValid = await _passwordResetService.ValidateTokenAsync(token, ct);
            return Ok(new { IsValid = isValid });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        
    }
}