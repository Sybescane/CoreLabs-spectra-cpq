using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Results;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Contract.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.OrderTemplates;

[ApiController]
[Authorize]
[Route("/api/v1/order-templates/{templateId:guid}/fields")]
public class OrderTemplateFieldsController(
    IRequestContextFactory requestContextFactory,
    IDispatcher dispatcher) : ControllerBase
{
    /// <summary>
    /// Добавить поле в форму
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Add(
        Guid templateId,
        [FromQuery] Guid formId,
        [FromBody] CreateFieldDto dto,
        CancellationToken ct)
    {
        var result = await dispatcher.Send(new AddOrderTemplateFieldCommand(requestContextFactory.RequireCompanyContext(), templateId, formId, dto.Type), ct);
        return result switch
        {
            FieldDefinitionDto field => Ok(field),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    /// <summary>
    /// Обновить поле
    /// </summary>
    [HttpPut("{fieldId:guid}")]
    public async Task<IActionResult> Update(
        Guid templateId,
        Guid fieldId,
        [FromBody] UpdateFieldDto dto,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new UpdateOrderTemplateFieldCommand(
                    requestContextFactory.RequireCompanyContext(),
                    templateId,
                    fieldId,
                    dto.Key,
                    dto.Name,
                    dto.Description,
                    dto.IsRequired,
                    dto.Config),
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
    /// Удалить поле
    /// </summary>
    [HttpDelete("{fieldId:guid}")]
    public async Task<IActionResult> Delete(
        Guid templateId,
        Guid fieldId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(new DeleteOrderTemplateFieldCommand(requestContextFactory.RequireCompanyContext(),templateId, fieldId), ct);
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
    }
}
