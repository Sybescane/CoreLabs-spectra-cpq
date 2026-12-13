using Core.CPQ.Framework.Api.Context;
using Core.CPQ.ProductConfigurator.Contract.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.CommercialOffers;

[ApiController]
[Authorize]
public class CommercialOfferController(
    ICommercialOfferService service,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpGet("api/v1/commercial-offer-templates")]
    public async Task<IActionResult> GetTemplates(CancellationToken ct)
    {
        var templates = await service.GetTemplatesAsync(ct);

        return Ok(templates);
    }

    [HttpGet("api/v1/orders/{orderId:guid}/commercial-offer/preview")]
    [Produces("text/html")]
    public async Task<IActionResult> Preview(
        Guid orderId,
        [FromQuery] string templateId = "classic",
        CancellationToken ct = default)
    {
        var html = await service.GeneratePreviewHtmlAsync(
            contextFactory.RequireCompanyContext(),
            orderId,
            templateId,
            ct);

        return Content(html, "text/html; charset=utf-8");
    }

    [HttpGet("api/v1/orders/{orderId:guid}/commercial-offer/pdf")]
    [Produces("application/pdf")]
    public async Task<IActionResult> DownloadPdf(
        Guid orderId,
        [FromQuery] string templateId = "classic",
        CancellationToken ct = default)
    {
        var pdfBytes = await service.GeneratePdfAsync(
            contextFactory.RequireCompanyContext(),
            orderId,
            templateId,
            ct);

        return File(
            pdfBytes,
            "application/pdf",
            $"commercial-offer-{orderId}.pdf");
    }
}
