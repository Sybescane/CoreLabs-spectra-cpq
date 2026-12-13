using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Helpers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.Event;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Microsoft.Extensions.Logging;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Event;

internal sealed class UpdateEventFieldValueCommandHandler(
    IEventRepository eventRepository,
    IEventTemplateRepository eventTemplateRepository,
    IFieldValueRepository fieldValueRepository,
    FieldValueValidator fieldValueValidator,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<UpdateEventFieldValueCommandHandler> logger)
    : ICommandHandler<UpdateEventFieldValueCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        UpdateEventFieldValueCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Updating field {FieldId} for event {EventId}",
            command.FieldId,
            command.EventId);

        var companyId = command.Context.CompanyId;
        var membershipId = command.Context.MembershipId;

        var existingEvent = await eventRepository.GetByIdAsync(command.EventId, companyId, ct)
                     ?? throw new NotFoundException<DomainEvent>(command.EventId);

        var template = await eventTemplateRepository.GetFull(existingEvent.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        var templateField = template.GetField(command.FieldId);

        var value = command.Value.Normalize();
        await fieldValueValidator.ValidateAsync(templateField, value);

        var fieldValue = await fieldValueRepository.GetSingle(
            FieldValueOwnerType.Event,
            command.EventId,
            command.FieldId,
            companyId,
            ct);

        var (mutatedFieldValue, isCreated) = existingEvent.SetFieldValue(
            template,
            templateField,
            fieldValue,
            value,
            membershipId);

        if (isCreated)
            await fieldValueRepository.AddAsync(mutatedFieldValue, ct);
        else
            fieldValueRepository.Update(mutatedFieldValue);

        eventRepository.Update(existingEvent);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Field {FieldId} updated for event {EventId}",
            command.FieldId,
            command.EventId);
    }
}
