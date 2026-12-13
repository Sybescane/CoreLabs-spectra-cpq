using Core.CPQ.Framework.Api.Authorization;
using Core.CPQ.WebPrices.Contract;
using Core.CPQ.WebPrices.Contract.Responses;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Core.CPQ.WebPrices.Api.Endpoints;

/// <summary>
/// Minimal HTTP API модуля WebPrices: запуск задач, просмотр статуса,
/// отмена/возобновление и скачивание Excel-файлов.
/// </summary>
public static class WebPricesApiEndpoints
{
    internal const string RoutePrefix = "/api/v1/web-prices";
    internal const string GetJobRouteName = "GetWebPriceJob";
    private const long MaxUploadSizeBytes = 50L * 1024 * 1024;

    public static IEndpointRouteBuilder MapWebPricesApiEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup(RoutePrefix)
            .WithTags("Web Prices")
            .RequireAuthorization()
            .RequireAuthorization(CpqAuthorizationPolicies.CompanyFeature(WebPricesFeatureIds.WebPriceSearch));

        group.MapGet("/jobs", WebPricesRequestHandlers.GetJobsAsync)
            .WithSummary("Возвращает список WebPrices-задач текущей компании.")
            .Produces<IReadOnlyCollection<WebPriceJobShortResponse>>(StatusCodes.Status200OK);

        group.MapPost("/jobs", WebPricesRequestHandlers.SubmitAsync)
            .WithSummary("Создает WebPrices-задачу по загруженному Excel-файлу.")
            .Accepts<WebPriceJobSubmitRequest>("multipart/form-data")
            .WithMetadata(new RequestSizeLimitAttribute(MaxUploadSizeBytes))
            .Produces<WebPriceJobSubmittedResponse>(StatusCodes.Status202Accepted)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/jobs/{jobId:guid}", WebPricesRequestHandlers.GetJobAsync)
            .WithName(GetJobRouteName)
            .WithSummary("Возвращает детальный статус WebPrices-задачи.")
            .Produces<WebPriceJobResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/jobs/{jobId:guid}/source", WebPricesRequestHandlers.GetSourceAsync)
            .WithSummary("Возвращает исходный Excel-файл WebPrices-задачи.")
            .Produces(StatusCodes.Status200OK, contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/jobs/{jobId:guid}/result", WebPricesRequestHandlers.GetResultAsync)
            .WithSummary("Возвращает итоговый Excel-файл WebPrices-задачи.")
            .Produces(StatusCodes.Status200OK, contentType: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status409Conflict);

        group.MapPost("/jobs/{jobId:guid}/cancel", WebPricesRequestHandlers.CancelAsync)
            .WithSummary("Отменяет WebPrices-задачу или search request.")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/jobs/{jobId:guid}/resume", WebPricesRequestHandlers.ResumeAsync)
            .WithSummary("Возобновляет отмененную или упавшую WebPrices-задачу.")
            .Produces(StatusCodes.Status202Accepted)
            .Produces(StatusCodes.Status404NotFound);

        return endpoints;
    }
}
