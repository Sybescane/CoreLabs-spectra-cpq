using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.Events;

[ApiController]
[Authorize]
[Route("api/v1/event-templates")]
public class EventTemplateController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    /// <summary>Получить краткий список шаблонов событий.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var templates = await dispatcher.Query(
            new GetAllEventTemplatesShortQuery(contextFactory.RequireCompanyContext()),
            ct);
        return Ok(templates);
    }

    /// <summary>Получить шаблон события по идентификатору.</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var template = await dispatcher.Query(
                new GetEventTemplateQuery(contextFactory.RequireCompanyContext(), id),
                ct);
            return Ok(template);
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

    /// <summary>Создать шаблон события.</summary>
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateEventTemplateDto dto,
        CancellationToken ct)
    {
        try
        {
            var id = await dispatcher.Send(
                new CreateEventTemplateCommand(
                    contextFactory.RequireRequestContext(),
                    dto.Name,
                    dto.Description,
                    dto.Statuses,
                    dto.Fields),
                ct);
            return Ok(id);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Изменить основную информацию шаблона события.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateEventTemplateDto dto,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new UpdateEventTemplateCommand(
                    contextFactory.RequireRequestContext(),
                    id,
                    dto.Name,
                    dto.Description),
                ct);
            return NoContent();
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

    /// <summary>Удалить шаблон события.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(new DeleteEventTemplateCommand(
                contextFactory.RequireCompanyContext(),
                id), ct);
            return NoContent();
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

    /// <summary>Получить поля шаблона события.</summary>
    [HttpGet("{templateId:guid}/fields")]
    public async Task<IActionResult> GetFields(Guid templateId, CancellationToken ct)
    {
        try
        {
            var fields = await dispatcher.Query(new GetEventTemplateFieldsQuery(
                contextFactory.RequireCompanyContext(),
                templateId), ct);
            return Ok(fields);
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

    /// <summary>Добавить поле в шаблон события.</summary>
    [HttpPost("{templateId:guid}/fields")]
    public async Task<IActionResult> AddField(
        Guid templateId,
        [FromBody] CreateFieldDto dto,
        CancellationToken ct)
    {
        try
        {
            var field = await dispatcher.Send(
                new AddEventTemplateFieldCommand(
                    contextFactory.RequireCompanyContext(),
                    templateId,
                    dto.Type.ToFieldLogicalType()),
                ct);
            return Ok(field);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Изменить поле шаблона события.</summary>
    [HttpPut("{templateId:guid}/fields/{fieldId:guid}")]
    public async Task<IActionResult> UpdateField(
        Guid templateId,
        Guid fieldId,
        [FromBody] UpdateFieldDto dto,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new UpdateEventTemplateFieldCommand(
                    contextFactory.RequireCompanyContext(),
                    templateId,
                    fieldId,
                    dto.Key,
                    dto.Name,
                    dto.Description,
                    dto.IsRequired,
                    dto.Config),
                ct);
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Удалить поле из шаблона события.</summary>
    [HttpDelete("{templateId:guid}/fields/{fieldId:guid}")]
    public async Task<IActionResult> DeleteField(
        Guid templateId,
        Guid fieldId,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(new DeleteEventTemplateFieldCommand(
                contextFactory.RequireCompanyContext(),
                templateId,
                fieldId), ct);
            return NoContent();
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
