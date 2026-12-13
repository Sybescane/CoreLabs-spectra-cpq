using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Queries.Event;
using Microsoft.Extensions.Logging;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Event;

internal sealed class GetAvailableEventStatusTransitionsQueryHandler(
    IEventRepository eventRepository,
    IEventTemplateRepository eventTemplateRepository,
    ILogger<GetAvailableEventStatusTransitionsQueryHandler> logger)
    : IQueryHandler<GetAvailableEventStatusTransitionsQuery, List<AvailableEventStatusTransitionResponse>>
{
    /// <inheritdoc />
    public async Task<List<AvailableEventStatusTransitionResponse>> Handle(
        GetAvailableEventStatusTransitionsQuery query,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Getting available status transitions for event {EventId}",
            query.EventId);

        var companyId = query.Company.CompanyId;

        var existingEvent = await eventRepository.GetByIdAsync(query.EventId, companyId, ct)
                     ?? throw new NotFoundException<DomainEvent>(query.EventId);

        var template = await eventTemplateRepository.GetFull(existingEvent.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        var availableStatuses = template.GetAvailableStatuses(existingEvent.CurrentStatusId);

        var transitions = availableStatuses
            .Select(x => new AvailableEventStatusTransitionResponse
            {
                Id = x.Id,
                Name = x.Name,
                Color = x.Color,
                IsFinal = x.IsFinal
            })
            .ToList();

        logger.LogInformation(
            "Found {TransitionCount} available status transitions for event {EventId}",
            transitions.Count,
            query.EventId);

        return transitions;
    }
}
