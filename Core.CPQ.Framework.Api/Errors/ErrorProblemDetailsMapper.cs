using Core.CPQ.Framework.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.Framework.Api.Errors;

public static class ErrorProblemDetailsMapper
{
    public static ProblemDetails ToProblemDetails(IErrorResult error, HttpContext httpContext)
    {
        var status = ToStatusCode(error.Type);

        var problemDetails = new ProblemDetails
        {
            Type = $"urn:cpq:problem:{ToProblemType(error.Type)}",
            Title = ToTitle(error.Type),
            Status = status,
            Detail = error.Message,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["code"] = error.Code;
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (error.Metadata is not null && error.Metadata.Count > 0)
        {
            problemDetails.Extensions["metadata"] = error.Metadata;
        }

        return problemDetails;
    }

    public static int ToStatusCode(ErrorType type)
    {
        return type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
    }

    private static string ToProblemType(ErrorType type)
    {
        return type switch
        {
            ErrorType.Validation => "validation",
            ErrorType.NotFound => "not-found",
            ErrorType.Forbidden => "forbidden",
            ErrorType.Unauthorized => "unauthorized",
            ErrorType.Conflict => "conflict",
            _ => "unexpected"
        };
    }

    private static string ToTitle(ErrorType type)
    {
        return type switch
        {
            ErrorType.Validation => "Validation failed",
            ErrorType.NotFound => "Resource not found",
            ErrorType.Forbidden => "Forbidden",
            ErrorType.Unauthorized => "Unauthorized",
            ErrorType.Conflict => "Conflict",
            _ => "Unexpected error"
        };
    }
}
