namespace Core.CPQ.Framework.Results;

public interface IErrorResult
{
    string Code { get; }

    string Message { get; }

    ErrorType Type { get; }

    IReadOnlyDictionary<string, object?>? Metadata => null;
}
