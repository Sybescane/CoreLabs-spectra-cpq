using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields;

public sealed class FieldDefinition : DomainEntity
{
    private FieldDefinition()
    {
    }

    private FieldDefinition(
        Guid id,
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config,
        int order)
        : base(id)
    {
        ChangeKey(key);
        Rename(name);
        Description = description;
        IsRequired = isRequired;
        Config = config ?? throw new ArgumentNullException(nameof(config));
        ChangeOrder(order);
    }

    public string Key { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsRequired { get; private set; }

    public FieldConfig Config { get; private set; } = null!;

    public FieldType Type => Config.Type;

    public int Order { get; private set; }

    public static FieldDefinition Create(
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config,
        int order)
    {
        return new FieldDefinition(
            Guid.NewGuid(),
            key,
            name,
            description,
            isRequired,
            config,
            order);
    }

    public static FieldDefinition Restore(
        Guid id,
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config,
        int order)
    {
        return new FieldDefinition(
            id,
            key,
            name,
            description,
            isRequired,
            config,
            order);
    }

    public FieldDefinition Copy()
    {
        return new FieldDefinition(
            Guid.NewGuid(),
            Key,
            Name,
            Description,
            IsRequired,
            Config,
            Order);
    }

    public void Update(
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        if (config.Type != Type)
            throw new InvalidOperationException(
                $"Cannot change field logical type from {Type} to {config.Type}");

        ChangeKey(key);
        Rename(name);
        Description = description;
        IsRequired = isRequired;
        Config = config;
    }

    public void ChangeKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Field key is required", nameof(key));

        Key = key.Trim();
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Field name is required", nameof(name));

        Name = name.Trim();
    }

    public void ChangeDescription(string? description)
    {
        Description = description;
    }

    public void ChangeRequired(bool isRequired)
    {
        IsRequired = isRequired;
    }

    public void ChangeConfig(FieldConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        if (config.Type != Type)
            throw new InvalidOperationException(
                $"Cannot change field logical type from {Type} to {config.Type}");

        Config = config;
    }

    public void ChangeOrder(int order)
    {
        if (order < 0)
            throw new InvalidOperationException("Field order cannot be negative");

        Order = order;
    }
}
