using Core.CPQ.Documents.Contract.Commands;
using Core.CPQ.Documents.Contract.Dto;
using Core.CPQ.Documents.Contract.Queries;
using Core.CPQ.Documents.Contract.Responses;
using Core.CPQ.Framework.Api.Context;
using CoreLabs.Cqrs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.Documents.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/document-templates")]
public sealed class DocumentTemplatesController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<DocumentTemplateListItemResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetList(
        [FromQuery] bool includeArchived = false,
        CancellationToken ct = default)
    {
        var response = await dispatcher.Query(
            new GetDocumentTemplatesQuery(
                contextFactory.RequireCompanyContext(),
                includeArchived),
            ct);

        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DocumentTemplateResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateDocumentTemplateRequest request,
        CancellationToken ct = default)
    {
        var response = await dispatcher.Send(
            new CreateDocumentTemplateCommand(
                contextFactory.RequireRequestContext(),
                request),
            ct);

        return Created($"/api/v1/document-templates/{response.Id}", response);
    }

    [HttpGet("{templateId:guid}")]
    [ProducesResponseType(typeof(DocumentTemplateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid templateId,
        CancellationToken ct = default)
    {
        var response = await dispatcher.Query(
            new GetDocumentTemplateQuery(
                contextFactory.RequireCompanyContext(),
                templateId),
            ct);

        return Ok(response);
    }

    [HttpPut("{templateId:guid}/draft")]
    [ProducesResponseType(typeof(DocumentTemplateVersionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateDraft(
        Guid templateId,
        [FromBody] UpdateDocumentTemplateDraftRequest request,
        CancellationToken ct = default)
    {
        var response = await dispatcher.Send(
            new UpdateDocumentTemplateDraftCommand(
                contextFactory.RequireRequestContext(),
                templateId,
                request),
            ct);

        return Ok(response);
    }

    [HttpPost("validate")]
    [ProducesResponseType(typeof(DocumentTemplateHtmlValidationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ValidateHtml(
        [FromBody] ValidateDocumentTemplateHtmlRequest request,
        CancellationToken ct = default)
    {
        var response = await dispatcher.Send(
            new ValidateDocumentTemplateHtmlCommand(
                contextFactory.RequireCompanyContext(),
                request),
            ct);

        return Ok(response);
    }
}
