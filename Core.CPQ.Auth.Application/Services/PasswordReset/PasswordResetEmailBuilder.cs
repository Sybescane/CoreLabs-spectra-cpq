using Core.CPQ.Framework.Config;
using Microsoft.Extensions.Options;

namespace Core.CPQ.Auth.Services.PasswordReset;

internal class PasswordResetEmailBuilder(IOptions<AppSettingsConfig> settingsConfig) : IPasswordResetEmailBuilder
{
    private readonly AppSettingsConfig _settingsConfig = settingsConfig.Value;

    public string BuildSubject() => "Восстановление пароля";

    public string BuildEmail(string token)
    {
        var appName = _settingsConfig.AppName;
        var frontendUrl = _settingsConfig.FrontendUrl;
        var resetLink = $"{frontendUrl}/reset-password?token={token}"; 

        return $"""
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <title>Восстановление пароля в {appName}</title>
                </head>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                        <h2 style='color: #2c3e50;'>Восстановление пароля</h2>
                        <p>Здравствуйте!</p>
                        <p>Мы получили запрос на сброс пароля для вашего аккаунта в {appName}. Если это были вы, перейдите по ссылке ниже:</p>
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{resetLink}' 
                               style='background-color: #3498db; color: white; padding: 12px 24px; text-decoration: none; border-radius: 4px; display: inline-block;'>
                                Сбросить пароль
                            </a>
                        </div>
                        <p>Эта ссылка действительна в течение 2 часов.</p>
                        <hr style='margin: 30px 0; border: none; border-top: 1px solid #eee;'>
                        <p style='font-size: 12px; color: #666;'>
                            Если вы не запрашивали сброс пароля, просто проигнорируйте это письмо. Ваш пароль останется прежним.
                        </p>
                    </div>
                </body>
                </html>
                """;
    }
}