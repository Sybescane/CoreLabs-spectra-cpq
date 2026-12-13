using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

public class OrderTemplate : DomainEntity
{
    private readonly List<OrderStatus> _statuses = [];

    private readonly List<OrderForm> _forms = [];

    private OrderTemplate()
    {
    }

    private OrderTemplate(
        Guid id,
        Guid companyId,
        string name,
        AuditInfo auditInfo)
        : base(id)
    {
        CompanyId = companyId;
        Name = name;
        AuditInfo = auditInfo;
    }

    public Guid CompanyId { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public int Version { get; private set; }

    public bool IsDefault { get; private set; }

    public AuditInfo AuditInfo { get; private set; } = null!;

    public IReadOnlyCollection<OrderStatus> Statuses => _statuses;

    public IReadOnlyCollection<OrderForm> Forms => _forms;

    public static string DefaultNameSearchPrefix => OrderTemplateNamePolicy.DefaultTemplateName;

    public string CopyNameSearchPrefix => OrderTemplateNamePolicy.GetCloneNameSearchPrefix(Name);

    public static OrderTemplate CreateDefault(
        Guid companyId,
        IReadOnlyCollection<string> existingNames,
        Guid membershipId)
    {
        var name = OrderTemplateNamePolicy.GenerateUniqueName(existingNames);

        return Create(
            companyId,
            name,
            membershipId);
    }

    public static OrderTemplate Create(
        Guid companyId,
        string name,
        Guid membershipId)
    {
        var template = new OrderTemplate(
            Guid.NewGuid(),
            companyId,
            name,
            AuditInfo.Create(membershipId));

        template.CreateDefaultWorkflow();

        return template;
    }

    public static OrderTemplate Restore(
        Guid id,
        Guid companyId,
        string name,
        string? description,
        int version,
        bool isDefault,
        AuditInfo auditInfo,
        IEnumerable<OrderForm>? forms = null,
        IEnumerable<OrderStatus>? statuses = null)
    {
        var template = new OrderTemplate(
            id,
            companyId,
            name,
            auditInfo)
        {
            Description = description,
            Version = version,
            IsDefault = isDefault
        };

        if (forms is not null)
            template._forms.AddRange(forms.OrderBy(x => x.Order));

        if (statuses is not null)
            template._statuses.AddRange(statuses);

        return template;
    }

    public OrderTemplate Copy(
        IReadOnlyCollection<string> existingNames,
        Guid membershipId)
    {
        var name = OrderTemplateNamePolicy.GenerateCloneName(
            Name,
            existingNames);

        var copy = new OrderTemplate(
            Guid.NewGuid(),
            CompanyId,
            name,
            AuditInfo.Create(membershipId))
        {
            Description = Description,
            Version = 1,
            IsDefault = false
        };

        copy._forms.AddRange(_forms.Select(x => x.CopyToTemplate(copy.Id)));
        copy.CreateDefaultWorkflow();

        return copy;
    }

    public void Rename(string name, Guid membershipId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Название пустое");

        Name = name;

        AuditInfo.Touch(membershipId);
    }

    public void ChangeDescription(
        string? description,
        Guid membershipId)
    {
        Description = description;

        AuditInfo.Touch(membershipId);
    }

    public OrderForm AddForm(
        string name,
        int order)
    {
        EnsureFormNameIsUnique(name);

        var form = OrderForm.Create(
            Id,
            name,
            order);

        _forms.Add(form);

        return form;
    }

    public OrderForm AddForm(string name)
    {
        var order = _forms.Count == 0
            ? 0
            : _forms.Max(x => x.Order) + 1;

        return AddForm(name, order);
    }

    public OrderForm GetForm(Guid formId)
    {
        return _forms.FirstOrDefault(x => x.Id == formId)
               ?? throw new InvalidOperationException("Форма не найдена");
    }

    public FieldDefinition AddDefaultFieldToForm(
        Guid formId,
        FieldType type)
    {
        var form = GetForm(formId);
        var key = GenerateDefaultFieldKey(type);

        EnsureFieldKeyIsUnique(key);

        return form.AddField(
            key,
            GetDefaultFieldName(type),
            description: null,
            isRequired: false,
            CreateDefaultConfig(type));
    }

    public FieldDefinition UpdateField(
        Guid fieldId,
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        EnsureFieldKeyIsUnique(key, fieldId);

        var field = GetField(fieldId);

        field.Update(
            key,
            name,
            description,
            isRequired,
            config);

        return field;
    }

    public FieldDefinition RemoveField(Guid fieldId)
    {
        var form = GetFormContainingField(fieldId);

        return form.RemoveField(fieldId);
    }

    public OrderForm RenameForm(
        Guid formId,
        string name)
    {
        EnsureFormNameIsUnique(name, formId);

        var form = GetForm(formId);
        form.Rename(name);

        return form;
    }

    public OrderForm RemoveForm(Guid formId)
    {
        var form = GetForm(formId);

        _forms.Remove(form);
        ReorderForms();

        return form;
    }

    public OrderStatus AddStatus(
        string name,
        string color,
        bool isStarted = false,
        bool isFinal = false)
    {
        if (_statuses.Any(x =>
                x.Name.Equals(name,
                    StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Статус '{name}' уже существует");
        }

        EnsureStartedStatusIsUnique(isStarted);

        var status = OrderStatus.Create(
            Id,
            CompanyId,
            name,
            color,
            isStarted,
            isFinal);

        _statuses.Add(status);

        return status;
    }

    public void RemoveStatus(Guid statusId)
    {
        var status = _statuses
            .FirstOrDefault(x => x.Id == statusId);

        if (status is null)
            return;

        if (status.IsStarted)
            throw new InvalidOperationException(
                "Нельзя удалить стартовый статус");

        _statuses.Remove(status);

        foreach (var s in _statuses)
        {
            s.RemoveTransitionTo(statusId);
        }
    }

    public OrderStatus GetStatus(Guid statusId)
    {
        return _statuses.FirstOrDefault(x => x.Id == statusId)
               ?? throw new InvalidOperationException(
                   "Статус не найден");
    }

    public OrderStatus UpdateStatus(
        Guid statusId,
        string name,
        string color,
        bool isStarted,
        bool isFinal)
    {
        var status = GetStatus(statusId);

        if (_statuses.Any(x =>
                x.Id != statusId &&
                x.Name.Equals(name,
                    StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Статус {name} уже существует");
        }

        EnsureStartedStatusIsUnique(isStarted, statusId);

        status.Update(
            name,
            color,
            isStarted,
            isFinal);

        return status;
    }

    private void EnsureStartedStatusIsUnique(
        bool isStarted,
        Guid? excludeStatusId = null)
    {
        if (isStarted && _statuses.Any(x =>
                (!excludeStatusId.HasValue || x.Id != excludeStatusId.Value) &&
                x.IsStarted))
        {
            throw new InvalidOperationException(
                "Стартовый статус уже существует");
        }
    }

    private void CreateDefaultWorkflow()
    {
        var draft = OrderStatus.CreateDraft(
            Id,
            CompanyId);

        var completed = OrderStatus.CreateCompleted(
            Id,
            CompanyId);

        draft.AllowTransitionTo(completed);

        _statuses.Add(draft);
        _statuses.Add(completed);
    }

    private void EnsureFormNameIsUnique(
        string name,
        Guid? excludeFormId = null)
    {
        if (_forms.Any(x =>
                (!excludeFormId.HasValue || x.Id != excludeFormId.Value) &&
                x.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Форма '{name.Trim()}' уже существует");
        }
    }

    private void ReorderForms()
    {
        var ordered = _forms
            .OrderBy(x => x.Order)
            .ToList();

        for (var i = 0; i < ordered.Count; i++)
            ordered[i].ChangeOrder(i);
    }

    private FieldDefinition GetField(Guid fieldId)
    {
        return _forms
                   .SelectMany(x => x.Fields)
                   .FirstOrDefault(x => x.Id == fieldId)
               ?? throw new InvalidOperationException("Field not found");
    }

    public OrderForm GetFormContainingField(Guid fieldId)
    {
        return _forms
                   .FirstOrDefault(x => x.Fields.Any(f => f.Id == fieldId))
               ?? throw new InvalidOperationException("Field not found");
    }

    private void EnsureFieldKeyIsUnique(
        string key,
        Guid? excludeFieldId = null)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Field key is required", nameof(key));

        if (_forms
            .SelectMany(x => x.Fields)
            .Any(x =>
                (!excludeFieldId.HasValue || x.Id != excludeFieldId.Value) &&
                x.Key.Equals(key.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Field with key '{key.Trim()}' already exists in template");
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
