namespace Core.CPQ.Framework.Mail.Models;

public class MailAttachment
{
    public string FileName { get; }
    public Stream ContentStream { get; }

    public MailAttachment(string fileName, Stream contentStream)
    {
        FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
        ContentStream = contentStream ?? throw new ArgumentNullException(nameof(contentStream));
    }
}
