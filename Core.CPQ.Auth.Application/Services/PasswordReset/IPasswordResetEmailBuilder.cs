namespace Core.CPQ.Auth.Services.PasswordReset;

internal interface IPasswordResetEmailBuilder
{
    string BuildSubject();
    string BuildEmail(string email);
}