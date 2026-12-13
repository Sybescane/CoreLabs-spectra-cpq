using Core.CPQ.Framework.Results;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.Framework.Api.Errors;

public static class ResultActionResultExtensions
{
    public static IActionResult ToProblem(this ControllerBase controller, IErrorResult error)
    {
        var problemDetails = ErrorProblemDetailsMapper.ToProblemDetails(
            error,
            controller.HttpContext);

        return controller.StatusCode(problemDetails.Status!.Value, problemDetails);
    }

    public static IActionResult ToEmptyResultProblem(this ControllerBase controller)
    {
        return controller.ToProblem(new Error(
            "result.empty",
            "Операция вернула пустой результат.",
            ErrorType.Conflict));
    }
}
