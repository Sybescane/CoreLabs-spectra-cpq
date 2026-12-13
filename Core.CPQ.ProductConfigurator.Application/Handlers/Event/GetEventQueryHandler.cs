using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Queries.Event;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Event;

internal sealed class GetEventQueryHandler(
    IEventRepository eventRepository,
    IEventTemplateRepository eventTemplateRepository,
    IFieldValueRepository fieldValueRepository,
    ILogger<GetEventQueryHandler> logger)
    : IQueryHandler<GetEventQuery, EventResponse>
{
    /// <inheritdoc />
    public async Task<EventResponse> Handle(
        GetEventQuery query,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Getting event {EventId}",
            query.EventId);

        var companyId = query.Company.CompanyId;

        var targetEvent = await eventRepository.GetByIdAsync(query.EventId, companyId, ct);

        if (targetEvent is null)
        {
            logger.LogWarning(
                "Event {EventId} not found for company {CompanyId}",
                query.EventId,
                companyId);
            throw new NotFoundException("Target event not found");
        }

        var template = await eventTemplateRepository.GetFull(targetEvent.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        var fieldValues = await fieldValueRepository.GetByOwner(
            FieldValueOwnerType.Event,
            targetEvent.Id,
            companyId,
            ct);

        var response = targetEvent.ToResponse(template, fieldValues);

        logger.LogInformation(
            "Event {EventId} found",
            query.EventId);

        return response;
    }
}
