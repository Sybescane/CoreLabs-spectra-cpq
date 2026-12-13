using Core.CPQ.Framework.Mail.Models;

namespace Core.CPQ.Framework.Mail.Contracts;

public interface IMailService
{
    Task SendAsync(MailData mailData, CancellationToken ct = default);
    Task SendBulkAsync(IEnumerable<MailData> mailDataList, CancellationToken ct = default);
}
