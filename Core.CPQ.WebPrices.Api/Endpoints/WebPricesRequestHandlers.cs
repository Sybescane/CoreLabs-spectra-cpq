using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Contract.Queries;
using Core.CPQ.WebPrices.Contract.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Core.CPQ.WebPrices.Api.Endpoints;

/// <summary>
/// Обработчики HTTP-запросов WebPrices. Каждый метод адаптирует HTTP-вход
/// к соответствующей command или query application layer.
/// </summary>
internal static class WebPricesRequestHandlers
{
    internal static async Task<IResult> GetJobsAsync(
        IDispatcher dispatcher,
        IRequestContextFactory contextFactory,
        CancellationToken ct)
    {
        var response = await dispatcher.Query(
            new GetWebPriceJobsQuery(contextFactory.RequireCompanyContext()),
            ct);

        return Results.Ok(response);
    }

    internal static async Task<IResult> SubmitAsync(
        [FromForm] WebPriceJobSubmitRequest request,
        IDispatcher dispatcher,
        IRequestContextFactory contextFactory,
        LinkGenerator links,
        HttpContext httpContext,
        CancellationToken ct)
    {
        var file = request.File;

        if (file is null)
            return Results.BadRequest(new { message = "Передайте Excel-файл в поле file." });

        if (file.Length == 0)
            return Results.BadRequest(new { message = "Файл не должен быть пустым." });

        try
        {
            await using var sourceStream = file.OpenReadStream();

            var jobId = await dispatcher.Send(
                new SubmitWebPriceJobCommand
                {
                    Context = contextFactory.RequireRequestContext(),
                    File = sourceStream,
                    FileName = file.FileName,
                    ContentType = file.ContentType,
                    MaxLinks = request.MaxLinks,
                    ProductColumn = request.GetProductColumn()
                },
                ct);

            var statusUrl = links.GetPathByName(
                httpContext,
                WebPricesApiEndpoints.GetJobRouteName,
                new { jobId })!;
            var response = new WebPriceJobSubmittedResponse
            {
                JobId = jobId,
                StatusUrl = statusUrl,
                ResultUrl = $"{WebPricesApiEndpoints.RoutePrefix}/jobs/{jobId}/result"
            };

            return Results.Accepted(statusUrl, response);
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
    }

    internal static async Task<IResult> GetJobAsync(Guid jobId, IDispatcher dispatcher, CancellationToken ct)
    {
        try
        {
            var response = await dispatcher.Query(new GetWebPriceJobQuery(jobId), ct);
            return Results.Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return Results.NotFound(new { message = ex.Message });
        }
    }

    internal static async Task<IResult> GetSourceAsync(Guid jobId, IDispatcher dispatcher, CancellationToken ct)
    {
        try
        {
            var response = await dispatcher.Query(new GetWebPriceJobSourceQuery(jobId), ct);
            return Results.File(response.File, response.ContentType, response.FileName);
        }
        catch (InvalidOperationException ex)
        {
            return Results.NotFound(new { message = ex.Message });
        }
    }

    internal static async Task<IResult> GetResultAsync(Guid jobId, IDispatcher dispatcher, CancellationToken ct)
    {
        try
        {
            var response = await dispatcher.Query(new GetWebPriceJobResultQuery(jobId), ct);
            return Results.File(response.File, response.ContentType, response.FileName);
        }
        catch (InvalidOperationException ex)
        {
            return Results.NotFound(new { message = ex.Message });
        }
        catch (DomainException ex)
        {
            return Results.Conflict(new { message = ex.Message });
        }
    }

    internal static async Task<IResult> CancelAsync(Guid jobId, IDispatcher dispatcher, CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(new CancelWebPriceJobCommand(jobId), ct);
            return Results.NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Results.NotFound(new { message = ex.Message });
        }
    }

    internal static async Task<IResult> ResumeAsync(
        Guid jobId,
        IDispatcher dispatcher,
        LinkGenerator links,
        HttpContext httpContext,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(new ResumeWebPriceJobCommand(jobId), ct);
            var statusUrl = links.GetPathByName(
                httpContext,
                WebPricesApiEndpoints.GetJobRouteName,
                new { jobId })!;
            return Results.Accepted(statusUrl);
        }
        catch (InvalidOperationException ex)
        {
            return Results.NotFound(new { message = ex.Message });
        }
    }
}
