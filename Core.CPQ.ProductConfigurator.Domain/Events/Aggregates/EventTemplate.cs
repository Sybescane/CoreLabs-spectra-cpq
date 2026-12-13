using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Events.Entities;
using Core.CPQ.ProductConfigurator.Domain.Events.ValueObjects;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;

namespace Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;

public class EventTemplate : DomainEntity
{
    private readonly List<FieldDefinition> _fields = [];
    private readonly List<EventStatus> _statuses = [];

    private EventTemplate()
    {
    }

    private EventTemplate(
        Guid id,
        Guid companyId,
        string name,
        string? description,
        int version,
        bool isDefault,
        AuditInfo auditInfo,
        IEnumerable<FieldDefinition>? fields = null,
        IEnumerable<EventStatus>? statuses = null)
        : base(id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Event template id is empty", nameof(id));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Template name is empty", nameof(name));

        if (version <= 0)
            throw new ArgumentException("Version must be greater than zero", nameof(version));

        CompanyId = companyId;
        Name = name.Trim();
        Description = description;
        Version = version;
        IsDefault = isDefault;
        AuditInfo = auditInfo ?? throw new ArgumentNullException(nameof(auditInfo));

        if (fields is not null)
            _fields.AddRange(fields.OrderBy(x => x.Order));

        if (statuses is not null)
            _statuses.AddRange(statuses);

        EnsureFieldsAreUnique();
        EnsureStatusesAreValid();
    }

    public Guid CompanyId { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public int Version { get; private set; }

    public bool IsDefault { get; private set; }

    public AuditInfo AuditInfo { get; private set; } = null!;

    public IReadOnlyCollection<FieldDefinition> Fields => _fields;

    public IReadOnlyCollection<EventStatus> Statuses => _statuses;

    public static EventTemplate Create(
        Guid companyId,
        string name,
        Guid membershipId,
        string? description = null)
    {
        return new EventTemplate(
            Guid.NewGuid(),
            companyId,
            name,
            description,
            version: 1,
            isDefault: false,
            AuditInfo.Create(membershipId));
    }

    public static EventTemplate Restore(
        Guid id,
        Guid companyId,
        string name,
        string? description,
        int version,
        bool isDefault,
        AuditInfo auditInfo,
        IEnumerable<FieldDefinition>? fields = null,
        IEnumerable<EventStatus>? statuses = null)
    {
        return new EventTemplate(
            id,
            companyId,
            name,
            description,
            version,
            isDefault,
            auditInfo,
            fields,
            statuses);
    }

    public void Rename(string name, Guid membershipId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Название шаблона события пустое");

        Name = name.Trim();
        AuditInfo.Touch(membershipId);
    }

    public void ChangeDescription(string? description, Guid membershipId)
    {
        Description = description;
        AuditInfo.Touch(membershipId);
    }

    public FieldDefinition AddDefaultField(
        FieldType type,
        FieldSchemaValidator schemaValidator)
    {
        return AddField(
            GenerateDefaultFieldKey(type),
            GetDefaultFieldName(type),
            description: null,
            isRequired: false,
            CreateDefaultConfig(type),
            schemaValidator);
    }

    public FieldDefinition AddField(
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config,
        FieldSchemaValidator schemaValidator)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(schemaValidator);

        EnsureFieldKeyIsUnique(key);

        var order = _fields.Count == 0
            ? 0
            : _fields.Max(x => x.Order) + 1;

        var templateField = FieldDefinition.Create(
            key,
            name,
            description,
            isRequired,
            config,
            order);

        schemaValidator.Validate(_fields.Append(templateField));

        _fields.Add(templateField);

        return templateField;
    }

    public EventStatus AddStatus(
        string name,
        string color,
        bool isStarted = false,
        bool isFinal = false)
    {
        if (_statuses.Any(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Статус '{name}' уже существует");

        if (isStarted && _statuses.Any(x => x.IsStarted))
            throw new InvalidOperationException("Стартовый статус уже существует");

        var status = EventStatus.Create(
            Id,
            CompanyId,
            name,
            color,
            isStarted,
            isFinal);

        _statuses.Add(status);

        return status;
    }

    /// <summary>Настраивает рабочий процесс шаблона события.</summary>
    /// <param name="statusDefinitions">Определения статусов и переходов.</param>
    public void ConfigureWorkflow(
        IReadOnlyCollection<EventWorkflowStatusDefinition> statusDefinitions)
    {
        ArgumentNullException.ThrowIfNull(statusDefinitions);

        if (_statuses.Count != 0)
            throw new InvalidOperationException("Workflow is already configured");

        if (statusDefinitions.Count == 0)
        {
            AddDefaultWorkflow();
            return;
        }

        var statusNames = statusDefinitions
            .Select(x => x.Name.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var unknownTransition = statusDefinitions
            .SelectMany(x => x.Transitions)
            .FirstOrDefault(x =>
                string.IsNullOrWhiteSpace(x) ||
                !statusNames.Contains(x.Trim()));

        if (unknownTransition is not null)
        {
            throw new ValidationException(
                $"Статус перехода '{unknownTransition}' не найден в шаблоне события");
        }

        var createdStatuses = new Dictionary<string, EventStatus>(StringComparer.OrdinalIgnoreCase);

        foreach (var definition in statusDefinitions)
        {
            var status = AddStatus(
                definition.Name,
                definition.Color,
                definition.IsStarted,
                definition.IsFinal);

            createdStatuses.Add(status.Name, status);
        }

        foreach (var definition in statusDefinitions)
        {
            var fromStatus = createdStatuses[definition.Name.Trim()];

            foreach (var transition in definition.Transitions)
            {
                var targetStatus = createdStatuses[transition.Trim()];
                AddTransition(fromStatus.Id, targetStatus.Id);
            }
        }

        EnsureWorkflowConfigured();
    }

    private void EnsureWorkflowConfigured()
    {
        if (_statuses.Count == 0)
        {
            AddDefaultWorkflow();
            return;
        }

        if (_statuses.All(x => !x.IsStarted))
            throw new ValidationException("Шаблон события должен содержать стартовый статус");

        EnsureStatusesAreValid();
    }

    public void DeleteStatus(Guid statusId)
    {
        if (statusId == Guid.Empty)
            throw new ArgumentException(
                "Status id is empty",
                nameof(statusId));

        var status = GetStatus(statusId);

        if (status.IsStarted)
            throw new InvalidOperationException(
                "Нельзя удалить стартовый статус");

        if (status.IsFinal)
            throw new InvalidOperationException(
                "Нельзя удалить конечный статус");

        _statuses.Remove(status);

        foreach (var remainingStatus in _statuses)
            remainingStatus.RemoveTransitionTo(statusId);
    }

    public FieldDefinition RemoveField(Guid fieldId)
    {
        var field = GetField(fieldId);

        _fields.Remove(field);

        var order = 0;
        foreach (var templateField in _fields.OrderBy(x => x.Order))
            templateField.ChangeOrder(order++);

        return field;
    }

    public EventStatus GetStatus(Guid statusId)
    {
        return _statuses.FirstOrDefault(x => x.Id == statusId)
               ?? throw new InvalidOperationException("Статус не найден");
    }

    /// <summary>Возвращает статусы, доступные для перехода из текущего статуса.</summary>
    /// <param name="currentStatusId">Идентификатор текущего статуса.</param>
    /// <returns>Доступные целевые статусы.</returns>
    public IReadOnlyCollection<EventStatus> GetAvailableStatuses(Guid currentStatusId)
    {
        var currentStatus = GetStatus(currentStatusId);

        var availableStatusIds = currentStatus.AllowedTransitionIds.ToHashSet();

        return Statuses
            .Where(status => availableStatusIds.Contains(status.Id))
            .ToList();
    }

    public EventStatus GetStartedStatus()
    {
        return _statuses.FirstOrDefault(x => x.IsStarted)
               ?? throw new InvalidOperationException("Стартовый статус не найден");
    }

    public FieldDefinition GetField(Guid fieldId)
    {
        var field = _fields.FirstOrDefault(x => x.Id == fieldId);

        if (field is null)
            throw new ValidationException($"Field '{fieldId}' not found in event template");

        return field;
    }

    public void EnsureNoUnknownFields(IEnumerable<string> fieldKeys)
    {
        ArgumentNullException.ThrowIfNull(fieldKeys);

        var fieldKeyList = fieldKeys.ToArray();

        if (fieldKeyList.Length == 0)
            return;

        var knownKeys = _fields
            .Select(x => x.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var unknownKeys = fieldKeyList
            .Where(x => !knownKeys.Contains(x))
            .ToArray();

        if (unknownKeys.Length != 0)
            throw new ValidationException($"Поля не найдены в шаблоне события: {string.Join(", ", unknownKeys)}");
    }

    public EventStatus UpdateStatus(
        Guid statusId,
        string name,
        string color,
        bool isStarted,
        bool isFinal)
    {
        var status = GetStatus(statusId);

        if (_statuses.Any(x =>
                x.Id != statusId &&
                string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Статус {name} уже существует");
        }

        if (isStarted && _statuses.Any(x => x.Id != statusId && x.IsStarted))
            throw new InvalidOperationException("Стартовый статус уже существует");

        status.Update(name, color, isStarted, isFinal);

        return status;
    }

    public void RemoveTransition(Guid fromStatusId, Guid targetStatusId)
    {
        var fromStatus = GetStatus(fromStatusId);
        var targetStatus = GetStatus(targetStatusId);

        fromStatus.RemoveTransitionTo(targetStatus.Id);
    }

    public bool AddTransition(Guid fromStatusId, Guid targetStatusId)
    {
        var fromStatus = GetStatus(fromStatusId);
        var targetStatus = GetStatus(targetStatusId);

        return fromStatus.AllowTransitionTo(targetStatus.Id);
    }

    public void AddDefaultWorkflow()
    {
        if (_statuses.Count != 0)
            return;

        var draft = EventStatus.CreateDraft(Id, CompanyId);
        var completed = EventStatus.CreateCompleted(Id, CompanyId);

        _statuses.Add(draft);
        _statuses.Add(completed);

        AddTransition(draft.Id, completed.Id);
    }

    public void UpdateField(
        Guid fieldId,
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config,
        FieldSchemaValidator schemaValidator)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(schemaValidator);

        var templateField = GetField(fieldId);

        var newKey = key.Trim();

        if (_fields.Any(x =>
                x.Id != fieldId &&
                string.Equals(x.Key, newKey, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Техническое имя должно быть уникальным в рамках шаблона. Поле '{newKey}' уже существует.");
        }

        var updatedField = FieldDefinition.Restore(
            templateField.Id,
            key,
            name,
            description,
            isRequired,
            config,
            templateField.Order);

        schemaValidator.Validate(_fields.Select(field =>
            field.Id == fieldId ? updatedField : field));

        templateField.Update(
            key,
            name,
            description,
            isRequired,
            config);
    }

    private void EnsureFieldsAreUnique()
    {
        if (_fields.Select(x => x.Id).Distinct().Count() != _fields.Count)
            throw new InvalidOperationException("Event template contains duplicated fields");

        if (_fields.Select(x => x.Key.ToUpperInvariant()).Distinct().Count() != _fields.Count)
            throw new InvalidOperationException("Event template contains duplicated field keys");

        if (_fields.Select(x => x.Order).Distinct().Count() != _fields.Count)
            throw new InvalidOperationException("Event template contains duplicated field orders");
    }

    private void EnsureStatusesAreValid()
    {
        if (_statuses.Any(x => x.EventTemplateId != Id))
            throw new InvalidOperationException("Event template contains status from another template");

        if (_statuses.Any(x => x.CompanyId != CompanyId))
            throw new InvalidOperationException("Event template contains status from another company");

        if (_statuses.Count(x => x.IsStarted) > 1)
            throw new InvalidOperationException("Event template contains multiple started statuses");

        if (_statuses.Select(x => x.Name.ToUpperInvariant()).Distinct().Count() != _statuses.Count)
            throw new InvalidOperationException("Event template contains duplicated status names");

        var statusIds = _statuses.Select(x => x.Id).ToHashSet();

        if (_statuses.Any(x => x.AllowedTransitionIds.Any(transitionId => !statusIds.Contains(transitionId))))
            throw new InvalidOperationException("Event template contains transition to unknown status");
    }

    private void EnsureFieldKeyIsUnique(
        string key,
        Guid? excludeFieldId = null)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Field key is required", nameof(key));

        if (_fields.Any(x =>
                (!excludeFieldId.HasValue || x.Id != excludeFieldId.Value) &&
                x.Key.Equals(key.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Field with key '{key.Trim()}' already exists in event template");
        }
    }

    private static string GenerateDefaultFieldKey(FieldType type)
    {
        return $"{type.ToString().ToLower()}_{Guid.NewGuid():N}".Substring(0, 12);
    }

    private static FieldConfig CreateDefaultConfig(FieldType type)
    {
        return type switch
        {
            FieldType.Text => new TextFieldConfig(),
            FieldType.Number => new NumberFieldConfig(),
            FieldType.Switch => new SwitchFieldConfig(),
            FieldType.Select => new SelectFieldConfig { Options = ["По умолчанию"] },
            FieldType.Date => new DateTimeFieldConfig(),
            FieldType.User => new UserFieldConfig(),
            _ => throw new InvalidOperationException($"Unsupported field type {type}")
        };
    }

    private static string GetDefaultFieldName(FieldType type)
    {
        return type switch
        {
            FieldType.Text => "Текст",
            FieldType.Number => "Число",
            FieldType.Switch => "Флаг",
            FieldType.Select => "Выбор",
            FieldType.Date => "Дата",
            FieldType.User => "Пользователь",
            _ => "Поле"
        };
    }
}
