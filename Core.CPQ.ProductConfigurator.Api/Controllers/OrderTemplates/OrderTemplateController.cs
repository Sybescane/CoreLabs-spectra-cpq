using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Results;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateStatuses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.OrderTemplates;

[ApiController]
[Authorize]
[Route("/api/v1/order-templates")]
public class OrderTemplateController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetList(CancellationToken cancellationToken)
    {
        try
        {
            var templates = await dispatcher.Query(
                new GetOrderTemplateShortListQuery(contextFactory.RequireCompanyContext()),
                cancellationToken);
            return Ok(templates);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTemplate(Guid id, CancellationToken cancellationToken)
    {
        var result = await dispatcher.Query(
            new GetOrderTemplateQuery(contextFactory.RequireCompanyContext(), id),
            cancellationToken);

        return result switch
        {
            OrderTemplateResponse template => Ok(template),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }
    
    [HttpPost]
    [SwaggerOperation(Summary = "Создание типа заказа")]
    public async Task<IActionResult> CreateTemplate(CancellationToken cancellationToken)
    {
        try
        {
            var template = await dispatcher.Send(
                new CreateOrderTemplateCommand(contextFactory.RequireRequestContext()),
                cancellationToken);
            return Ok(template);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpPost("{id:guid}/clone")]
    [SwaggerOperation(Summary = "Клонирование типа заказа")]
    public async Task<IActionResult> CloneOrderTemplate(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var clonedTemplate = await dispatcher.Send(
                new CloneOrderTemplateCommand(contextFactory.RequireRequestContext(), id),
                cancellationToken);
            return Ok(clonedTemplate);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }


    [HttpPut("{id:guid}")]
    [SwaggerOperation(Summary = "Обновить имя и описание типа заказа")]
    public async Task<IActionResult> UpdateTemplateInfo(
        Guid id,
        [FromBody] UpdateOrderTemplateInfoDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            await dispatcher.Send(
                new UpdateOrderTemplateInfoCommand(contextFactory.RequireRequestContext(), id, dto),
                cancellationToken);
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
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpGet("{templateId:guid}/statuses")]
    public async Task<IActionResult> GetStatuses(Guid templateId, CancellationToken ct)
    {
        try
        {
            return Ok(await dispatcher.Query(
                new GetOrderTemplateStatusesQuery(contextFactory.RequireCompanyContext(), templateId),
                ct));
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
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpPost("{templateId:guid}/statuses")]
    public async Task<IActionResult> AddStatus(
        Guid templateId,
        [FromBody] CreateOrderTemplateStatusDto dto,
        CancellationToken ct)
    {
        try
        {
            var id = await dispatcher.Send(
                new AddOrderTemplateStatusCommand(
                    contextFactory.RequireCompanyContext(),
                    templateId,
                    dto),
                ct);
            return Ok(id);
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
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    [SwaggerOperation(Summary = "Удаление типа заказа")]
    public async Task<IActionResult> DeleteOrderTemplate(Guid id, CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(new DeleteOrderTemplateCommand(
                contextFactory.RequireCompanyContext(),
                id), ct);
            return Ok();
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
}
