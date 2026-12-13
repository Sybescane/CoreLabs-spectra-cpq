namespace Core.CPQ.Framework.Mail.Exceptions;

public class MailSendException : Exception
{
    public MailSendException(string message) : base(message) { }
    public MailSendException(string message, Exception innerException) : base(message, innerException) { }
}
