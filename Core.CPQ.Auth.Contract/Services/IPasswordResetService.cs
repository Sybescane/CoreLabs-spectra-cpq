using Core.CPQ.Auth.Contract.Dto.PasswordResets;

namespace Core.CPQ.Auth.Contract.Services;

public interface IPasswordResetService
{
    Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default);
    
    Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default);
    
    Task<bool> ValidateTokenAsync(string token, CancellationToken ct = default);
}