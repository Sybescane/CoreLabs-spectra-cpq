namespace Core.CPQ.Auth.Contract.Dto.PasswordResets;

public record ResetPasswordRequest(string Token, string NewPassword);