using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Results;

namespace Core.CPQ.OrganizationAccess.Application.Handlers;

internal static class UsersResultErrors
{
    public static Error ToError(Exception exception, string defaultCode)
    {
        return exception switch
        {
            NotFoundException => Error.NotFound(defaultCode, exception.Message),
            ArgumentException => Error.Validation(defaultCode, exception.Message),
            InvalidOperationException when IsNotFoundMessage(exception.Message)
                => Error.NotFound(defaultCode, exception.Message),
            InvalidOperationException => Error.Conflict(defaultCode, exception.Message),
            _ => throw exception
        };
    }

    private static bool IsNotFoundMessage(string message)
    {
        return message.Contains("not found", StringComparison.OrdinalIgnoreCase)
               || message.Contains("не найден", StringComparison.OrdinalIgnoreCase)
               || message.Contains("не найдена", StringComparison.OrdinalIgnoreCase)
               || message.Contains("не найдено", StringComparison.OrdinalIgnoreCase);
    }
}
