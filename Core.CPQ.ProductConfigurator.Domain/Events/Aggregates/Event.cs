using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Domain.Fields;

namespace Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;

public class Event : DomainEntity, IFieldValueOwner
{
    private Event()
    {
    }

    private Event(
        Guid id,
        Guid companyId,
        Guid templateId,
        Guid currentStatusId,
        string eventName,
        DateTime startedAt,
        DateTime endsAt,
        Guid? executorId,
        string dataJson,
        AuditInfo auditInfo)
        : base(id)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (templateId == Guid.Empty)
            throw new ArgumentException("Template id is empty", nameof(templateId));

        if (currentStatusId == Guid.Empty)
            throw new ArgumentException("Current status id is empty", nameof(currentStatusId));

        if (string.IsNullOrWhiteSpace(eventName))
            throw new ArgumentException("Event name is empty", nameof(eventName));

        if (startedAt.Kind != DateTimeKind.Utc)
            throw new DomainException("Event start time must be UTC.");

        if (endsAt.Kind != DateTimeKind.Utc)
            throw new DomainException("Event end time must be UTC.");

        if (endsAt <= startedAt)
            throw new DomainException("Event end time must be greater than start time.");

        CompanyId = companyId;
        TemplateId = templateId;
        CurrentStatusId = currentStatusId;
        EventName = eventName.Trim();
        StartedAt = startedAt;
        EndsAt = endsAt;
        ExecutorId = executorId;
        DataJson = string.IsNullOrWhiteSpace(dataJson) ? "{}" : dataJson;
        AuditInfo = auditInfo ?? throw new ArgumentNullException(nameof(auditInfo));
    }

    public Guid CompanyId { get; private set; }

    public Guid TemplateId { get; private set; }

    public Guid CurrentStatusId { get; private set; }

    public EventStatus? CurrentStatus { get; private set; }

    public string EventName { get; private set; } = null!;

    public DateTime StartedAt { get; private set; }

    /// <summary>Дата и время окончания события.</summary>
    public DateTime EndsAt { get; private set; }

    /// <summary>Идентификатор назначенного исполнителя.</summary>
    public Guid? ExecutorId { get; private set; }

    public string DataJson { get; private set; } = "{}";

    public AuditInfo AuditInfo { get; private set; } = null!;

    public FieldValueOwnerType FieldValueOwnerType => FieldValueOwnerType.Event;

    public static Event Create(
        Guid companyId,
        EventTemplate template,
        Guid currentStatusId,
        DateTime startedAt,
        DateTime endsAt,
        string dataJson,
        Guid membershipId)
    {
        ArgumentNullException.ThrowIfNull(template);

        if (template.CompanyId != companyId)
            throw new InvalidOperationException("Event template belongs to another company");

        return new Event(
            Guid.NewGuid(),
            companyId,
            template.Id,
            currentStatusId,
            template.Name,
            startedAt,
            endsAt,
            executorId: null,
            dataJson,
            AuditInfo.Create(membershipId));
    }

    public static Event Restore(
        Guid id,
        Guid companyId,
        Guid templateId,
        Guid currentStatusId,
        string eventName,
        DateTime startedAt,
        DateTime endsAt,
        string dataJson,
        AuditInfo auditInfo,
        EventStatus? currentStatus = null,
        Guid? executorId = null)
    {
        var domainEvent = new Event(
            id,
            companyId,
            templateId,
            currentStatusId,
            eventName,
            startedAt,
            endsAt,
            executorId,
            dataJson,
            auditInfo);

        domainEvent.CurrentStatus = currentStatus;

        return domainEvent;
    }

    /// <summary>Проверяет пересечение события с заданным периодом.</summary>
    /// <param name="startedAt">Начало периода.</param>
    /// <param name="endsAt">Окончание периода.</param>
    /// <returns><see langword="true"/>, если периоды пересекаются.</returns>
    public bool Overlaps(DateTime startedAt, DateTime endsAt)
    {
        return StartedAt < endsAt && startedAt < EndsAt;
    }

    /// <summary>Назначает исполнителя события.</summary>
    /// <param name="executorId">Идентификатор исполнителя.</param>
    /// <param name="membershipId">Идентификатор участника, выполняющего изменение.</param>
    public void AssignExecutor(Guid executorId, Guid membershipId)
    {
        if (executorId == Guid.Empty)
            throw new ArgumentException("Executor id is empty", nameof(executorId));

        ExecutorId = executorId;
        AuditInfo.Touch(membershipId);
    }

    public void ChangeStatus(
        EventStatus currentStatus,
        EventStatus targetStatus,
        Guid membershipId)
    {
        ArgumentNullException.ThrowIfNull(currentStatus);
        ArgumentNullException.ThrowIfNull(targetStatus);

        if (currentStatus.Id != CurrentStatusId)
            throw new InvalidOperationException("Текущий статус события не совпадает");

        if (!currentStatus.CanTransitionTo(targetStatus.Id))
            throw new InvalidOperationException("Переход запрещён");

        CurrentStatusId = targetStatus.Id;
        CurrentStatus = targetStatus;
        AuditInfo.Touch(membershipId);
    }

    public void SetStatus(Guid statusId, Guid membershipId)
    {
        if (statusId == Guid.Empty)
            throw new ArgumentException("Status id is empty", nameof(statusId));

        CurrentStatusId = statusId;
        AuditInfo.Touch(membershipId);
    }

    public (FieldValue FieldValue, bool IsCreated) SetFieldValue(
        EventTemplate template,
        FieldDefinition templateField,
        FieldValue? existingValue,
        object? value,
        Guid? membershipId = null)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(templateField);

        if (template.Id != TemplateId)
            throw new ValidationException("Event template does not belong to event");

        if (template.CompanyId != CompanyId)
            throw new ValidationException("Event template belongs to another company");

        var fieldDefinition = template.Fields.FirstOrDefault(x => x.Id == templateField.Id);

        if (fieldDefinition is null)
            throw new ValidationException("Field does not belong to event template");

        if (existingValue is not null)
        {
            EnsureFieldValueBelongsToEvent(existingValue, templateField.Id);

            existingValue.SetValue(value);
            TouchIfNeeded(membershipId);

            return (existingValue, false);
        }

        var createdValue = FieldValueFactory.CreateDefaultValue(this, fieldDefinition);
        createdValue.SetValue(value);
        TouchIfNeeded(membershipId);

        return (createdValue, true);
    }

    private void TouchIfNeeded(Guid? membershipId)
    {
        if (membershipId.HasValue)
            AuditInfo.Touch(membershipId.Value);
    }

    private void EnsureFieldValueBelongsToEvent(FieldValue fieldValue, Guid fieldId)
    {
        if (fieldValue.OwnerType != FieldValueOwnerType.Event)
            throw new ValidationException("Field value owner type is invalid");

        if (fieldValue.OwnerId != Id)
            throw new ValidationException("Field value belongs to another owner");

        if (fieldValue.CompanyId != CompanyId)
            throw new ValidationException("Field value belongs to another company");

        if (fieldValue.FieldId != fieldId)
            throw new ValidationException("Field value belongs to another field");
    }
}
