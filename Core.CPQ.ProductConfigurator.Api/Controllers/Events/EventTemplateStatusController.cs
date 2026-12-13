using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplateStatuses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.Events;

[ApiController]
[Authorize]
[Route("api/v1/event-templates/{templateId:guid}/statuses")]
public class EventTemplateStatusController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    /// <summary>Получить статусы шаблона события.</summary>
    [HttpGet]
    public async Task<IActionResult> GetStatuses(Guid templateId, CancellationToken ct)
    {
        try
        {
            var statuses = await dispatcher.Query(
                new GetEventTemplateStatusesQuery(contextFactory.RequireCompanyContext(), templateId),
                ct);
            return Ok(statuses);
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

    /// <summary>Добавить статус в шаблон события.</summary>
    [HttpPost]
    public async Task<IActionResult> AddStatus(
        Guid templateId,
        [FromBody] CreateEventTemplateStatusDto dto,
        CancellationToken ct)
    {
        try
        {
            var id = await dispatcher.Send(
                new AddEventTemplateStatusesCommand(
                    contextFactory.RequireCompanyContext(),
                    templateId,
                    dto.Name,
                    dto.Color,
                    dto.IsStarted,
                    dto.IsFinal),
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
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Изменить статус шаблона события.</summary>
    [HttpPut("{statusId:guid}")]
    public async Task<IActionResult> UpdateStatus(
        Guid templateId,
        Guid statusId,
        [FromBody] UpdateEventTemplateStatusDto dto,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new UpdateEventTemplateStatusCommand(
                    contextFactory.RequireCompanyContext(),
                    templateId,
                    statusId,
                    dto.Name,
                    dto.Color,
                    dto.IsStarted,
                    dto.IsFinal),
                ct);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
    }

    /// <summary>Удалить статус из шаблона события.</summary>
    [HttpDelete("{statusId:guid}")]
    public async Task<IActionResult> DeleteStatus(
        Guid templateId,
        Guid statusId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new DeleteEventTemplateStatusCommand(
                    contextFactory.RequireCompanyContext(),
                    templateId,
                    statusId),
                ct);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
    }

    /// <summary>Добавить переход между статусами шаблона события.</summary>
    [HttpPost("{statusId:guid}/transitions/{targetStatusId:guid}")]
    public async Task<IActionResult> AddTransition(
        Guid templateId,
        Guid statusId,
        Guid targetStatusId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new AddEventTemplateStatusTransitionCommand(
                    contextFactory.RequireCompanyContext(),
                    templateId,
                    statusId,
                    targetStatusId),
                ct);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
    }

    /// <summary>Удалить переход между статусами шаблона события.</summary>
    [HttpDelete("{statusId:guid}/transitions/{targetStatusId:guid}")]
    public async Task<IActionResult> RemoveTransition(
        Guid templateId,
        Guid statusId,
        Guid targetStatusId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new RemoveEventTemplateStatusTransitionCommand(
                    contextFactory.RequireCompanyContext(),
                    templateId,
                    statusId,
                    targetStatusId),
                ct);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
    }
}
