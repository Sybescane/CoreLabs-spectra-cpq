using Core.CPQ.Framework.Api.Context;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.OrderTemplates;

[ApiController]
[Authorize]
[Route("api/v1/statuses/{statusId:guid}")]
public class OrderTemplateStatusController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpPut("")]
    public async Task<IActionResult> UpdateStatus(
        [FromBody] UpdateOrderTemplateStatusDto dto,
        Guid statusId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new UpdateOrderTemplateStatusCommand(
                    contextFactory.RequireCompanyContext(),
                    statusId,
                    dto),
                ct);
            return Ok();
        }
        catch (InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpDelete("")]
    public async Task<IActionResult> DeleteStatus(
        Guid statusId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new DeleteOrderTemplateStatusCommand(
                    contextFactory.RequireCompanyContext(),
                    statusId),
                ct);
            return NoContent();
        }
        catch (InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpPost("transitions/{targetStatusId:guid}")]
    public async Task<IActionResult> AddTransition(
        Guid statusId,
        Guid targetStatusId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new AddOrderTemplateStatusTransitionCommand(
                    contextFactory.RequireCompanyContext(),
                    statusId,
                    targetStatusId),
                ct);
            return Ok();
        }
        catch (InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }

    [HttpDelete("transitions/{targetStatusId:guid}")]
    public async Task<IActionResult> RemoveTransition(
        Guid statusId,
        Guid targetStatusId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new RemoveOrderTemplateStatusTransitionCommand(
                    contextFactory.RequireCompanyContext(),
                    statusId,
                    targetStatusId),
                ct);
            return Ok();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
}
