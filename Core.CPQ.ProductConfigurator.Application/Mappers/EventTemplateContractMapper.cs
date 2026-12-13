using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Mappers;

internal static class EventTemplateContractMapper
{
    public static EventTemplateDto ToContract(this EventTemplate template)
    {
        var statusesById = template.Statuses.ToDictionary(x => x.Id);

        return new EventTemplateDto(
            template.Id.ToString(),
            template.CompanyId.ToString(),
            template.Name,
            template.Description,
            template.Statuses.Select(x => x.ToContract(statusesById)).ToList(),
            template.Fields
                .OrderBy(x => x.Order)
                .Select(x => x.ToContract(template.CompanyId))
                .ToList());
    }

    private static EventStatusDto ToContract(
        this EventStatus status,
        IReadOnlyDictionary<Guid, EventStatus> statusesById)
    {
        return new EventStatusDto
        {
            Id = status.Id,
            Name = status.Name,
            Color = status.Color,
            IsStarted = status.IsStarted,
            IsFinal = status.IsFinal,
            Transitions = status.AllowedTransitionIds
                .Select(x => statusesById.TryGetValue(x, out var targetStatus) ? targetStatus.Name : null)
                .Where(x => x is not null)
                .Select(x => x!)
                .ToList()
        };
    }
}
