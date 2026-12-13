using MailKit.Net.Smtp;

namespace Core.CPQ.Framework.Mail.Contracts;

public interface ISmtpClientFactory : IAsyncDisposable
{
    Task<ISmtpClient> CreateConnectedClientAsync(CancellationToken ct = default);
    void ReturnClientToPool(ISmtpClient client);
}