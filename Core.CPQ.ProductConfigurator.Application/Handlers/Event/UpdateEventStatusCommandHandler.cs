using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.Event;
using Microsoft.Extensions.Logging;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Event;

internal sealed class UpdateEventStatusCommandHandler(
    IEventRepository eventRepository,
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<UpdateEventStatusCommandHandler> logger)
    : ICommandHandler<UpdateEventStatusCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        UpdateEventStatusCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Updating event {EventId} status to {TargetStatusId}",
            command.EventId,
            command.TargetStatusId);

        var companyId = command.Context.CompanyId;
        var membershipId = command.Context.MembershipId;

        var existingEvent = await eventRepository.GetByIdAsync(command.EventId, companyId, ct)
                     ?? throw new NotFoundException<DomainEvent>(command.EventId);

        var template = await eventTemplateRepository.GetFull(existingEvent.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        var currentStatus = template.GetStatus(existingEvent.CurrentStatusId);
        var targetStatus = template.GetStatus(command.TargetStatusId);

        existingEvent.ChangeStatus(currentStatus, targetStatus, membershipId);

        eventRepository.Update(existingEvent);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Event {EventId} status changed from {PreviousStatusId} to {TargetStatusId}",
            command.EventId,
            currentStatus.Id,
            targetStatus.Id);
    }
}
