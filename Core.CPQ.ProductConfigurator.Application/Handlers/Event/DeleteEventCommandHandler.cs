using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.Event;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Microsoft.Extensions.Logging;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Event;

internal sealed class DeleteEventCommandHandler(
    IEventRepository eventRepository,
    IFieldValueRepository fieldValueRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<DeleteEventCommandHandler> logger)
    : ICommandHandler<DeleteEventCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        DeleteEventCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Deleting event {EventId}",
            command.EventId);

        var companyId = command.Company.CompanyId;

        var existingEvent = await eventRepository.GetByIdAsync(command.EventId, companyId, ct)
                     ?? throw new NotFoundException<DomainEvent>(command.EventId);

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        try
        {
            await fieldValueRepository.DeleteByOwner(
                FieldValueOwnerType.Event,
                command.EventId,
                companyId,
                ct);

            eventRepository.Delete(existingEvent);

            await unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }

        logger.LogInformation(
            "Event {EventId} deleted",
            command.EventId);
    }
}
