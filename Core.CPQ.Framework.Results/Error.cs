namespace Core.CPQ.Framework.Results;

public sealed record Error(
    string Code,
    string Message,
    ErrorType Type,
    IReadOnlyDictionary<string, object?>? Metadata = null) : IErrorResult
{
    public static Error Validation(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
    {
        return new Error(code, message, ErrorType.Validation, metadata);
    }

    public static Error NotFound(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
    {
        return new Error(code, message, ErrorType.NotFound, metadata);
    }

    public static Error Forbidden(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
    {
        return new Error(code, message, ErrorType.Forbidden, metadata);
    }

    public static Error Unauthorized(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
    {
        return new Error(code, message, ErrorType.Unauthorized, metadata);
    }

    public static Error Conflict(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
    {
        return new Error(code, message, ErrorType.Conflict, metadata);
    }
}
