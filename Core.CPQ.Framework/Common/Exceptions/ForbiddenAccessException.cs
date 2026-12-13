namespace Core.CPQ.Framework.Common.Exceptions;

// TODO: для безопасности выпилить и кидать NotFound вместо него
public class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException() : base("Forbidden access exception") { }
    public ForbiddenAccessException(string message) : base(message) { }
}