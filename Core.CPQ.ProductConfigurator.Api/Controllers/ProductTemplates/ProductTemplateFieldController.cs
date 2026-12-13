using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Results;
using Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Application.Models;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.ProductTemplates;

[ApiController]
[Authorize]
[Route("/api/v1/product-templates/{templateId:guid}/fields")]
public class ProductTemplateFieldController(
    IProductTemplateService service,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Add(
        Guid templateId,
        [FromBody] CreateProductFieldRequest dto,
        CancellationToken ct)
    {
        var result = await service.AddFieldAsync(
            contextFactory.RequireCompanyContext(),
            templateId,
            dto,
            ct);

        return result switch
        {
            FieldDefinitionDto field => Ok(field),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpPut("{fieldKey:guid}")]
    public async Task<IActionResult> Update(
        Guid templateId,
        Guid fieldKey,
        [FromBody] UpdateProductFieldRequest dto,
        CancellationToken ct)
    {
        try
        {
            await service.UpdateFieldAsync(
                contextFactory.RequireCompanyContext(),
                templateId,
                fieldKey,
                dto,
                ct);
            return NoContent();
        }
        catch (NotFoundException) { return NotFound(); }
        catch (ForbiddenAccessException) { return Forbid(); }
        catch (InvalidOperationException e) { return BadRequest(e.Message); }
    }

    [HttpDelete("{fieldKey:guid}")]
    public async Task<IActionResult> Delete(
        Guid templateId,
        Guid fieldKey,
        CancellationToken ct)
    {
        try
        {
            await service.DeleteFieldAsync(
                contextFactory.RequireCompanyContext(),
                templateId,
                fieldKey,
                ct);
            return NoContent();
        }
        catch (NotFoundException) { return NotFound(); }
        catch (ForbiddenAccessException) { return Forbid(); }
    }
}
