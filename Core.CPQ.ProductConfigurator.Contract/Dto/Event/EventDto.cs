using System.Text.Json;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;

namespace Core.CPQ.ProductConfigurator.Contract.Dto.Event;

/// <summary>
/// Полное представление события.
/// </summary>
/// <param name="Id">Идентификатор события.</param>
/// <param name="CompanyId">Идентификатор компании.</param>
/// <param name="TemplateId">Идентификатор шаблона события.</param>
/// <param name="TemplateName">Название шаблона события.</param>
/// <param name="StartedAt">Дата и время начала события.</param>
/// <param name="EndsAt">Дата и время окончания события.</param>
/// <param name="ExecutorId">Идентификатор исполнителя.</param>
/// <param name="EventData">Значения пользовательских полей события.</param>
/// <param name="Status">Текущий статус события.</param>
/// <param name="Fields">Описание и значения полей события.</param>
/// <param name="Created">Дата и время создания события.</param>
/// <param name="Updated">Дата и время последнего изменения события.</param>
public record  EventResponse(
    Guid Id,
    Guid CompanyId,
    Guid TemplateId,
    string TemplateName,
    DateTime StartedAt,
    DateTime EndsAt,
    Guid? ExecutorId,
    JsonElement EventData,
    EventStatusResponse? Status,
    List<EventFieldDataResponse> Fields,
    DateTime Created,
    DateTime Updated);
