using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Results;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.Framework.Api.Errors;

internal sealed class CoreExceptionHandler(
    ILogger<CoreExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var expectedError = MapExpectedException(exception);
        var problemDetails = expectedError is null
            ? ToUnexpectedProblemDetails(httpContext)
            : ErrorProblemDetailsMapper.ToProblemDetails(expectedError, httpContext);

        if (problemDetails.Status >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled exception was mapped to problem details with code {ErrorCode}",
                problemDetails.Extensions["code"]);
        }
        else
        {
            logger.LogWarning(
                exception,
                "Expected exception was mapped to problem details with code {ErrorCode}",
                problemDetails.Extensions["code"]);
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;
        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }

    private static Error? MapExpectedException(Exception exception)
    {
        return exception switch
        {
            ValidationException validationException => Error.Validation(
                "validation.failed",
                validationException.Message),

            DomainException domainException => Error.Validation(
                "domain.rule_failed",
                domainException.Message),

            NotFoundException notFoundException => Error.NotFound(
                "resource.not_found",
                string.IsNullOrWhiteSpace(notFoundException.Message)
                    ? "Resource not found"
                    : notFoundException.Message),

            ForbiddenAccessException forbiddenAccessException => Error.Forbidden(
                "access.forbidden",
                forbiddenAccessException.Message),

            UnauthorizedAccessException unauthorizedAccessException => Error.Unauthorized(
                "auth.unauthorized",
                unauthorizedAccessException.Message),

            InvalidDataException invalidDataException => Error.Conflict(
                "conflict.invalid_data",
                invalidDataException.Message),

            InvalidOperationException invalidOperationException => Error.Validation(
                "operation.invalid",
                invalidOperationException.Message),

            ArgumentException argumentException => Error.Validation(
                "argument.invalid",
                argumentException.Message),

            _ => null
        };
    }

    private static ProblemDetails ToUnexpectedProblemDetails(HttpContext httpContext)
    {
        var problemDetails = new ProblemDetails
        {
            Type = "urn:cpq:problem:unexpected",
            Title = "Unexpected error",
            Status = StatusCodes.Status500InternalServerError,
            Detail = "Unexpected server error.",
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["code"] = "error.unexpected";
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

        return problemDetails;
    }
}
