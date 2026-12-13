using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

public class OrderForm
{
    private readonly List<FieldDefinition> _fields = [];

    private OrderForm()
    {
    }

    private OrderForm(
        Guid id,
        Guid orderTemplateId,
        string name,
        int order,
        IEnumerable<FieldDefinition>? fields = null)
    {
        Id = id;
        OrderTemplateId = orderTemplateId;
        Rename(name);
        ChangeOrder(order);

        if (fields is not null)
            _fields.AddRange(fields.OrderBy(x => x.Order));
    }

    public Guid Id { get; private set; }

    public Guid OrderTemplateId { get; private set; }

    public string Name { get; private set; } = null!;

    public int Order { get; private set; }

    public IReadOnlyCollection<FieldDefinition> Fields => _fields;

    public static OrderForm Create(
        Guid orderTemplateId,
        string name,
        int order)
    {
        if (orderTemplateId == Guid.Empty)
            throw new ArgumentException("Order template id is empty", nameof(orderTemplateId));

        return new OrderForm(
            Guid.NewGuid(),
            orderTemplateId,
            name,
            order);
    }

    public static OrderForm Restore(
        Guid id,
        Guid orderTemplateId,
        string name,
        int order,
        IEnumerable<FieldDefinition>? fields = null)
    {
        return new OrderForm(
            id,
            orderTemplateId,
            name,
            order,
            fields);
    }

    public FieldDefinition AddField(
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        if (_fields.Any(x => x.Key.Equals(key.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Field with key '{key.Trim()}' already exists in form");

        var order = _fields.Count == 0
            ? 0
            : _fields.Max(x => x.Order) + 1;

        var field = FieldDefinition.Create(
            key,
            name,
            description,
            isRequired,
            config,
            order);

        _fields.Add(field);

        return field;
    }

    public FieldDefinition RemoveField(Guid fieldId)
    {
        var field = _fields.FirstOrDefault(x => x.Id == fieldId)
                    ?? throw new InvalidOperationException("Field not found");

        _fields.Remove(field);

        return field;
    }

    public OrderForm CopyToTemplate(Guid orderTemplateId)
    {
        var form = Create(
            orderTemplateId,
            Name,
            Order);

        form._fields.AddRange(_fields.Select(x => x.Copy()));

        return form;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Название формы пустое");

        Name = name.Trim();
    }

    public void SetName(string name) => Rename(name);

    public void ChangeOrder(int order)
    {
        if (order < 0)
            throw new InvalidOperationException("Порядок формы не может быть отрицательным");

        Order = order;
    }
}
