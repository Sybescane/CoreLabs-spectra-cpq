using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Mappers;

internal static class EventTemplateStatusResponseMapper
{
    public static EventStatusResponse ToResponse(this EventStatus status)
    {
        return new EventStatusResponse
        {
            Id = status.Id,
            TemplateId = status.EventTemplateId,
            Name = status.Name,
            Color = status.Color,
            IsStarted = status.IsStarted,
            IsFinal = status.IsFinal,
            Transitions = status.AllowedTransitionIds
                .Select(x => x.ToString())
                .ToList()
        };
    }
}