using Core.CPQ.Framework.Mail.Models;

namespace Core.CPQ.Framework.Mail.Helpers;

public class MailDataBuilder
{
    private readonly List<string> _to = new();
    private readonly List<string> _bcc = new();
    private readonly List<string> _cc = new();
    private readonly List<MailAttachment> _attachments = new();
    private string? _from;
    private string? _displayName;
    private string? _replyTo;
    private string? _replyToName;
    private string _subject = string.Empty;
    private string? _body;
    private string? _htmlBody;

    public MailDataBuilder To(string email)
    {
        if (!string.IsNullOrWhiteSpace(email))
            _to.Add(email.Trim());
        return this;
    }

    public MailDataBuilder To(IEnumerable<string> emails)
    {
        _to.AddRange(emails.Where(email => !string.IsNullOrWhiteSpace(email)).Select(email => email.Trim()));
        return this;
    }

    public MailDataBuilder WithSubject(string subject)
    {
        _subject = subject ?? string.Empty;
        return this;
    }

    public MailDataBuilder WithBody(string body)
    {
        _body = body;
        return this;
    }

    public MailDataBuilder WithHtmlBody(string htmlBody)
    {
        _htmlBody = htmlBody;
        return this;
    }

    public MailDataBuilder WithFrom(string from)
    {
        _from = from;
        return this;
    }

    public MailDataBuilder WithDisplayName(string displayName)
    {
        _displayName = displayName;
        return this;
    }

    public MailDataBuilder WithReplyTo(string replyTo, string? replyToName = null)
    {
        _replyTo = replyTo;
        _replyToName = replyToName;
        return this;
    }

    public MailDataBuilder WithAttachment(string fileName, Stream contentStream)
    {
        _attachments.Add(new MailAttachment(fileName, contentStream));
        return this;
    }

    public MailData Build()
    {
        if (!_to.Any())
            throw new InvalidOperationException("At least one recipient is required");

        if (string.IsNullOrWhiteSpace(_subject))
            throw new InvalidOperationException("Subject is required");

        return new MailData(
            _to,
            _subject,
            _body,
            _from,
            _htmlBody,
            _displayName,
            _replyTo,
            _replyToName,
            _bcc,
            _cc,
            _attachments);
    }
}