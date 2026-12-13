using Core.CPQ.ProductConfigurator.Application.Helpers;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.Application.Mappers;

internal static class EventResponseMapper
{
    /// <summary>Преобразует событие в полное контрактное представление.</summary>
    public static EventResponse ToResponse(
        this DomainEvent domainEvent,
        EventTemplate? template,
        IReadOnlyCollection<FieldValue> fieldValues)
    {
        var fields = BuildFieldResponses(template, fieldValues);

        var eventData = fields.Count == 0
            ? EventDataExtractor.ParseEventDataJson(domainEvent.DataJson)
            : EventDataExtractor.ToEventDataJsonElement(fields.ToDictionary(x => x.Key, x => x.Value));

        return new EventResponse(
            domainEvent.Id,
            domainEvent.CompanyId,
            domainEvent.TemplateId,
            template?.Name ?? domainEvent.EventName,
            domainEvent.StartedAt,
            domainEvent.EndsAt,
            domainEvent.ExecutorId,
            eventData,
            domainEvent.ToStatusResponse(),
            fields,
            domainEvent.AuditInfo.CreatedAt,
            domainEvent.AuditInfo.UpdatedAt);
    }

    /// <summary>Преобразует событие в краткое контрактное представление.</summary>
    public static EventShortResponse ToShortResponse(
        this DomainEvent domainEvent,
        string? executorFio = null)
    {
        return new EventShortResponse
        {
            Id = domainEvent.Id,
            TemplateId = domainEvent.TemplateId,
            TemplateName = domainEvent.EventName,
            StartedAt = domainEvent.StartedAt,
            EndsAt = domainEvent.EndsAt,
            ExecutorId = domainEvent.ExecutorId,
            ExecutorFio = executorFio,
            Status = domainEvent.ToShortStatusResponse()
        };
    }

    /// <summary>Преобразует текущий статус события в контрактное представление.</summary>
    public static EventStatusResponse? ToStatusResponse(this DomainEvent domainEvent)
    {
        var status = domainEvent.CurrentStatus;

        if (status is null)
            return null;

        return new EventStatusResponse
        {
            Id = status.Id,
            TemplateId = status.EventTemplateId,
            Name = status.Name,
            Color = status.Color,
            IsStarted = status.IsStarted,
            IsFinal = status.IsFinal,
            Transitions = status.AllowedTransitionIds.Select(x => x.ToString()).ToList()
        };
    }

    private static EventShortStatusResponse? ToShortStatusResponse(this DomainEvent domainEvent)
    {
        var status = domainEvent.CurrentStatus;

        if (status is null)
            return null;

        return new EventShortStatusResponse
        {
            Id = status.Id,
            Name = status.Name,
            Color = status.Color,
            IsStarted = status.IsStarted,
            IsFinal = status.IsFinal
        };
    }

    private static List<EventFieldDataResponse> BuildFieldResponses(
        EventTemplate? template,
        IReadOnlyCollection<FieldValue> fieldValues)
    {
        if (template is null)
            return [];

        var fieldValueByFieldId = fieldValues.ToDictionary(x => x.FieldId);

        return template.Fields
            .OrderBy(x => x.Order)
            .Select(field =>
            {
                fieldValueByFieldId.TryGetValue(field.Id, out var fieldValue);

                return new EventFieldDataResponse
                {
                    FieldId = field.Id,
                    Key = field.Key,
                    Value = fieldValue?.GetValue()
                };
            })
            .ToList();
    }
}
