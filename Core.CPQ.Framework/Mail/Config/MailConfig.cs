namespace Core.CPQ.Framework.Mail.Config;

public class MailConfig
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = true;
    public int Timeout { get; set; } = 30000;
    public int MaxConnectionPoolSize { get; set; } = 10;
    public TimeSpan ConnectionLifetime { get; set; } = TimeSpan.FromHours(1);
}
