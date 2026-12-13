using Core.CPQ.Framework.Config;
using Microsoft.Extensions.Options;

namespace Core.CPQ.Auth.Services;

internal class InvitationEmailBuilder(IOptions<AppSettingsConfig> settingsConfig) : IInvitationEmailBuilder
{
    private readonly AppSettingsConfig _settingsConfig = settingsConfig.Value;

    public string BuildInvitationSubject()
    {
        return "Приглашение в систему";
    }

    public string BuildInvitationEmail(string token, string userEmail)
    {
        var appName = _settingsConfig.AppName;
        var supportEmail = _settingsConfig.SupportEmail;
        var frontendUrl = _settingsConfig.FrontendUrl;
        var invitationLink = $"{frontendUrl}/accept-invitation?token={token}";

        return $"""
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <title>Приглашение в {appName}</title>
                </head>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                        <h2 style='color: #2c3e50;'>Приглашение в {appName}</h2>
                        
                        <p>Здравствуйте!</p>
                        
                        <p>Вас пригласили присоединиться к {appName}. Для завершения регистрации перейдите по ссылке ниже:</p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{invitationLink}' 
                               style='background-color: #3498db; color: white; padding: 12px 24px; 
                                      text-decoration: none; border-radius: 4px; display: inline-block;'>
                                Завершить регистрацию
                            </a>
                        </div>
                        
                        <p>Или скопируйте ссылку в адресную строку браузера:</p>
                        <p style='word-break: break-all; background-color: #f8f9fa; padding: 10px; 
                                  border-radius: 4px; font-size: 14px;'>
                            {invitationLink}
                        </p>
                        
                        <p>Эта ссылка действительна в течение 7 дней.</p>
                        
                        <hr style='margin: 30px 0; border: none; border-top: 1px solid #eee;'>
                        
                        <p style='font-size: 12px; color: #666;'>
                            Если вы не запрашивали приглашение, просто проигнорируйте это письмо.<br>
                            По вопросам обращайтесь в службу поддержки: {supportEmail}
                        </p>
                    </div>
                </body>
                </html>
                """;
    }
}