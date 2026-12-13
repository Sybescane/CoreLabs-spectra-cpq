using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Contract.Commands.Event;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Queries.Event;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.Events;

[ApiController]
[Authorize]
[Route("api/v1/events")]
public class EventController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    /// <summary>
    /// Получить краткий список событий для календаря
    /// </summary>
    [HttpGet("calendar")]
    public async Task<ActionResult<List<EventShortResponse>>> GetCalendarEvents(
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to,
        CancellationToken ct)
    {
        try
        {
            var events = await dispatcher.Query(new GetEventsShortQuery(
                contextFactory.RequireCompanyContext(),
                from,
                to), ct);
            return Ok(events);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Получить одно событие по ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<EventResponse>> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var evt = await dispatcher.Query(new GetEventQuery(
                contextFactory.RequireCompanyContext(),
                id), ct);
            return Ok(evt);
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }

    }

    /// <summary>
    /// Создать новое событие
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEventRequest dto, CancellationToken ct)
    {
        try
        {
            var id = await dispatcher.Send(
                new CreateEventCommand(
                    contextFactory.RequireRequestContext(),
                    dto.EventTemplateId,
                    dto.StartedAt,
                    dto.EndsAt,
                    dto.EventData),
                ct);
            return Ok(id);
        }
        catch (ValidationException ve)
        {
            return BadRequest(new { message = ve.Message });
        }
        catch (InvalidDataException ide)
        {
            return Conflict(new { message = ide.Message });
        }
        catch (InvalidOperationException ioe)
        {
            return NotFound(new { message = ioe.Message });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Назначить исполнителя события
    /// </summary>
    [HttpPatch("{eventId:guid}/executor")]
    public async Task<IActionResult> AssignExecutor(
        Guid eventId,
        [FromBody] AssignExecutorToEventRequest request,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new AssignExecutorToEventCommand(
                    contextFactory.RequireRequestContext(),
                    eventId,
                    request.ExecutorId),
                ct);
            return Ok();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (DomainException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Обновить поле события
    /// </summary>
    [HttpPut("{eventId:guid}/fields/{fieldId:guid}")]
    public async Task<IActionResult> UpdateField(
        Guid eventId,
        Guid fieldId,
        [FromBody] JsonElement value,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(new UpdateEventFieldValueCommand(
                contextFactory.RequireRequestContext(),
                eventId,
                fieldId,
                value), ct);
            return Ok();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Получить доступные переходы статуса события
    /// </summary>
    [HttpGet("{eventId:guid}/status/transitions")]
    public async Task<IActionResult> GetStatusTransitions(Guid eventId, CancellationToken ct)
    {
        try
        {
            var transitions = await dispatcher.Query(
                new GetAvailableEventStatusTransitionsQuery(
                    contextFactory.RequireCompanyContext(),
                    eventId),
                ct);
            return Ok(transitions);
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Обновить статус события
    /// </summary>
    [HttpPatch("{eventId:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid eventId,
        [FromBody] UpdateEventStatusRequest request,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new UpdateEventStatusCommand(
                    contextFactory.RequireRequestContext(),
                    eventId,
                    request.TargetStatusId),
                ct);
            return Ok();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    /// <summary>
    /// Удалить событие
    /// </summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(new DeleteEventCommand(
                contextFactory.RequireCompanyContext(),
                id), ct);
            return NoContent();
        }
        catch (ForbiddenAccessException)
        {
            return Forbid();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}
