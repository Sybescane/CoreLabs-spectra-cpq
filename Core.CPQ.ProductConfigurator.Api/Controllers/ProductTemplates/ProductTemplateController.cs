using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Results;
using Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.ProductTemplates;

[ApiController]
[Authorize]
[Route("/api/v1/product-templates")]
public class ProductTemplateController(
    IProductTemplateService productTemplateService,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductTemplateShortResponse>>> GetTemplates(CancellationToken cancellationToken)
    {
        var templates = await productTemplateService.GetTemplatesAsync(
            contextFactory.RequireCompanyContext(),
            cancellationToken);
        return Ok(templates);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTemplate(Guid id, CancellationToken cancellationToken)
    {
        var result = await productTemplateService.GetTemplateAsync(
            contextFactory.RequireCompanyContext(),
            id,
            cancellationToken);

        return result switch
        {
            ProductTemplateResponse template => Ok(template),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpPost]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateProductTemplateDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await productTemplateService.CreateTemplateAsync(
                contextFactory.RequireCompanyContext(),
                dto,
                cancellationToken);
            return CreatedAtAction(nameof(GetTemplate), new { id }, id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateTemplate(
        Guid id, 
        [FromBody] ProductTemplateRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await productTemplateService.UpdateProductTemplateAsync(
                contextFactory.RequireCompanyContext(),
                id,
                request,
                cancellationToken);
            return NoContent();
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPatch("{id:guid}/rename")]
    public async Task<IActionResult> Rename(
        Guid id,
        [FromBody] RenameProductTemplateDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            await productTemplateService.RenameProductTemplateAsync(
                contextFactory.RequireCompanyContext(),
                id,
                dto,
                cancellationToken);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ValidationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteTemplate(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await productTemplateService.DeleteProductTemplateAsync(
                contextFactory.RequireCompanyContext(),
                id,
                cancellationToken);
            return NoContent();
        }
        catch (InvalidDataException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
