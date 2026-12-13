namespace Core.CPQ.Framework.Mail.Models;

public class MailData
{
    public List<string> To { get; set; }
    public List<string> Bcc { get; }
    public List<string> Cc { get; }
    public string? From { get; }
    public string? DisplayName { get; }
    public string? ReplyTo { get; }
    public string? ReplyToName { get; }
    public string Subject { get; }
    public string? Body { get; }
    public string? HtmlBody { get; }
    public List<MailAttachment> Attachments { get; }

    public MailData(
        List<string> to,
        string subject,
        string? body = null,
        string? from = null,
        string? htmlBody = null,
        string? displayName = null,
        string? replyTo = null,
        string? replyToName = null,
        List<string>? bcc = null,
        List<string>? cc = null,
        List<MailAttachment>? attachments = null)
    {
        To = to?.Where(email => !string.IsNullOrWhiteSpace(email)).ToList()
             ?? [];
        Bcc = bcc?.Where(email => !string.IsNullOrWhiteSpace(email)).ToList()
              ?? [];
        Cc = cc?.Where(email => !string.IsNullOrWhiteSpace(email)).ToList()
             ?? [];
        Attachments = attachments ?? [];

        From = from;
        DisplayName = displayName;
        ReplyTo = replyTo;
        ReplyToName = replyToName;
        Subject = subject;
        Body = body;
        HtmlBody = htmlBody;
    }
}
