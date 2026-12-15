using Core.CPQ.Framework.Mail.Config;
using Core.CPQ.Framework.Mail.Contracts;
using Core.CPQ.Framework.Mail.Exceptions;
using Core.CPQ.Framework.Mail.Models;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Core.CPQ.Framework.Mail.Services;

public class MailService : IMailService
{
    private readonly ISmtpClientFactory _smtpClientFactory;
    private readonly MailConfig _defaultConfig;
    private readonly ILogger<MailService> _logger;

    public MailService(
        ISmtpClientFactory smtpClientFactory, 
        MailConfig config, 
        ILogger<MailService> logger)
    {
        _smtpClientFactory = smtpClientFactory;
        _defaultConfig = config;
        _logger = logger;
    }

    public async Task SendAsync(MailData mailData, CancellationToken ct = default)
    {
        if (mailData == null)
        {
            throw new ArgumentNullException(nameof(mailData));
        }

        if (!mailData.To.Any())
        {
            throw new ArgumentException("At least one recipient is required", nameof(mailData));
        }

        ISmtpClient? client = null;
        try
        {
            client = await _smtpClientFactory.CreateConnectedClientAsync(ct);
            var message = CreateMimeMessage(mailData);
            await client.SendAsync(new MailKit.SendRequest(message), ct);

            _logger.LogInformation("Email sent successfully to {To}", string.Join(", ", mailData.To));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {To}. Subject: {Subject}",
                string.Join(", ", mailData.To), mailData.Subject);
            throw new MailSendException("Failed to send email", ex);
        }
        finally
        {
            if (client != null)
            {
                _smtpClientFactory.ReturnClientToPool(client);
            }
        }
    }

    public async Task SendBulkAsync(IEnumerable<MailData> mailDataList, CancellationToken ct = default)
    {
        if (mailDataList == null)
        {
            throw new ArgumentNullException(nameof(mailDataList));
        }

        var tasks = mailDataList.Select(mailData => SendAsync(mailData, ct));
        await Task.WhenAll(tasks);
    }

    private MimeMessage CreateMimeMessage(MailData mailData)
    {
        var message = new MimeMessage();

        // From
        message.From.Add(new MailboxAddress(
            mailData.DisplayName ?? _defaultConfig.DisplayName,
            mailData.From ?? _defaultConfig.From
        ));

        // Reply-To
        if (!string.IsNullOrEmpty(mailData.ReplyTo))
        {
            var replyToAddress = new MailboxAddress(
                mailData.ReplyToName ?? mailData.DisplayName ?? _defaultConfig.DisplayName,
                mailData.ReplyTo);
            message.ReplyTo.Add(replyToAddress);
        }

        // Recipients
        AddRecipients(message.To, mailData.To);
        AddRecipients(message.Cc, mailData.Cc);
        AddRecipients(message.Bcc, mailData.Bcc);

        // Subject & Body
        message.Subject = mailData.Subject ?? string.Empty;
        message.Body = CreateMessageBody(mailData);

        return message;
    }

    private static void AddRecipients(InternetAddressList list, IEnumerable<string> addresses)
    {
        foreach (var address in addresses.Where(a => !string.IsNullOrWhiteSpace(a)))
        {
            list.Add(MailboxAddress.Parse(address.Trim()));
        }
    }

    private static MimeEntity CreateMessageBody(MailData mailData)
    {
        var builder = new BodyBuilder();

        if (!string.IsNullOrEmpty(mailData.HtmlBody))
        {
            builder.HtmlBody = mailData.HtmlBody;
        }

        if (!string.IsNullOrEmpty(mailData.Body))
        {
            builder.TextBody = mailData.Body;
        }

        foreach (var attachment in mailData.Attachments)
        {
            builder.Attachments.Add(attachment.FileName, attachment.ContentStream);
        }

        return builder.ToMessageBody();
    }
}
