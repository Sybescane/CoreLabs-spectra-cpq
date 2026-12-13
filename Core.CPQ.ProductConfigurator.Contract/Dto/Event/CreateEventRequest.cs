
namespace Core.CPQ.ProductConfigurator.Contract.Dto.Event;

/// <summary>
/// Запрос на создание события.
/// </summary>
/// <param name="EventTemplateId">Идентификатор шаблона события.</param>
/// <param name="StartedAt">Дата и время начала события.</param>
/// <param name="EndsAt">Дата и время окончания события.</param>
/// <param name="EventData">Значения пользовательских полей события.</param>
public record CreateEventRequest(
    Guid EventTemplateId,
    DateTimeOffset StartedAt,
    DateTimeOffset EndsAt,
    object? EventData);
