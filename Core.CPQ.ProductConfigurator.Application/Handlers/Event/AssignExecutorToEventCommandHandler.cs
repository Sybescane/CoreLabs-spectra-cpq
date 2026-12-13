using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.Event;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.Extensions.Logging;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Event;

internal sealed class AssignExecutorToEventCommandHandler(
    IMembershipDirectoryService membershipDirectoryService,
    IEventRepository eventRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<AssignExecutorToEventCommandHandler> logger)
    : ICommandHandler<AssignExecutorToEventCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        AssignExecutorToEventCommand command,
        CancellationToken ct = default)
    {
        var companyId = command.Context.CompanyId;
        var membershipId = command.Context.MembershipId;

        var existingEvent = await eventRepository.GetByIdAsync(command.EventId, companyId, ct)
                     ?? throw new NotFoundException<DomainEvent>(command.EventId);

        var executor = await membershipDirectoryService.GetByIdAsync(command.Context.Company, command.ExecutorId, ct);
        
        if (executor is null || executor.CompanyId != companyId)
            throw new NotFoundException("Executor not found");

        var hasOverlap = await eventRepository.HasExecutorOverlapAsync(
            companyId,
            command.ExecutorId,
            existingEvent.StartedAt,
            existingEvent.EndsAt,
            existingEvent.Id,
            ct);

        if (hasOverlap)
            throw new DomainException("Executor has another event in the specified period.");

        existingEvent.AssignExecutor(command.ExecutorId, membershipId);
        eventRepository.Update(existingEvent);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Executor {ExecutorId} assigned to event {EventId}",
            command.ExecutorId,
            command.EventId);
    }
}
