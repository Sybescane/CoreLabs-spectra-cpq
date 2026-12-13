using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Helpers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.Event;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Microsoft.Extensions.Logging;
using DomainEvent = Core.CPQ.ProductConfigurator.Domain.Events.Aggregates.Event;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Event;

internal sealed class CreateEventCommandHandler(
    IEventRepository eventRepository,
    IEventTemplateRepository eventTemplateRepository,
    IFieldValueRepository fieldValueRepository,
    FieldValueValidator fieldValueValidator,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<CreateEventCommandHandler> logger)
    : ICommandHandler<CreateEventCommand, Guid>
{
    /// <inheritdoc />
    public async Task<Guid> Handle(
        CreateEventCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Creating event from template {TemplateId} for period starting at {StartedAt}",
            command.EventTemplateId,
            command.StartedAt);

        var companyId = command.Context.CompanyId;
        var membershipId = command.Context.MembershipId;

        var template = await eventTemplateRepository.GetFull(
            command.EventTemplateId,
            companyId,
            ct) ?? throw new NotFoundException("Шаблон события не найден");

        var defaultStatus = template.GetStartedStatus();

        var eventDataByKey = EventDataExtractor.Extract(command.EventData, out var jsonEventData);

        template.EnsureNoUnknownFields(eventDataByKey.Keys);

        var createdEvent = DomainEvent.Create(
            companyId,
            template,
            defaultStatus.Id,
            command.StartedAt.UtcDateTime,
            command.EndsAt.UtcDateTime,
            jsonEventData,
            membershipId);

        var fieldValues = await CreateInitialFieldValuesAsync(
            createdEvent,
            template,
            eventDataByKey);

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        try
        {
            await eventRepository.AddAsync(createdEvent, ct);

            if (fieldValues.Count != 0)
                await fieldValueRepository.AddRangeAsync(fieldValues.ToArray(), ct);

            await unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }

        logger.LogInformation(
            "Event {EventId} created from template {TemplateId} with {FieldValueCount} field values",
            createdEvent.Id,
            template.Id,
            fieldValues.Count);

        return createdEvent.Id;
    }

    private async Task<List<FieldValue>> CreateInitialFieldValuesAsync(
        DomainEvent createdEvent,
        EventTemplate template,
        IReadOnlyDictionary<string, object?> eventDataByKey)
    {
        var result = new List<FieldValue>();

        foreach (var templateField in template.Fields.OrderBy(x => x.Order))
        {
            var field = template.GetField(templateField.Id);
            var value = field.Config.GetDefaultValue();

            if (eventDataByKey.TryGetValue(field.Key, out var rawValue))
                value = rawValue.Normalize();

            await fieldValueValidator.ValidateAsync(field, value);

            var (fieldValue, _) = createdEvent.SetFieldValue(
                template,
                field,
                existingValue: null,
                value: value);

            result.Add(fieldValue);
        }

        return result;
    }
}
