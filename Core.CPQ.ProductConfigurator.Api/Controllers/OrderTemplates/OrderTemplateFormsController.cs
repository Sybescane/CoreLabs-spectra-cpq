using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateForms;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateForms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.OrderTemplates;

[ApiController]
[Authorize]
[Route("/api/v1/order-templates/{templateId:guid}/forms")]
public class OrderTemplateFormsController(
    IRequestContextFactory requestContextFactory,
    IDispatcher dispatcher) : ControllerBase
{
    /// <summary>
    /// Получить все формы с полями
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(Guid templateId, CancellationToken ct)
    {
        try
        {
            var result = await dispatcher.Query(
                new GetOrderTemplateFormsQuery(requestContextFactory.RequireCompanyContext(), templateId),
                ct);
            return Ok(result);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Создать новую форму
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AddForm(
        Guid templateId,
        [FromBody] CreateFormRequest dto,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new AddOrderTemplateFormCommand(requestContextFactory.RequireCompanyContext(), templateId, dto.Name),
                ct);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
        catch (InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
    }
    
    /// <summary>
    /// Переименовать форму
    /// </summary>
    [HttpPatch("{formId:guid}")]
    public async Task<IActionResult> RenameForm(
        Guid templateId,
        Guid formId,
        [FromBody] RenameFormRequest dto,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new RenameOrderTemplateFormCommand(
                    requestContextFactory.RequireCompanyContext(),
                    templateId,
                    formId,
                    dto.Name),
                ct);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Удалить форму
    /// </summary>
    [HttpDelete("{formId:guid}")]
    public async Task<IActionResult> DeleteForm(
        Guid templateId,
        Guid formId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new DeleteOrderTemplateFormCommand(
                    requestContextFactory.RequireCompanyContext(),
                    templateId,
                    formId),
                ct);
            return Ok();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
