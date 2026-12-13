namespace Core.CPQ.ProductConfigurator.Contract.Models;

public enum FieldLogicalTypeDto
{
    Text,
    Number,
    Switch,
    Select,
    Date,
    User
}

public enum FieldStorageTypeDto
{
    Text,
    Number,
    Boolean,
    Date,
    Jsonb
}

public record FieldDefinitionDto
{
    public Guid Id { get; init; }

    public Guid CompanyId { get; init; }

    public required string Key { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public bool IsRequired { get; init; }

    public FieldLogicalTypeDto LogicalType { get; init; }

    public FieldStorageTypeDto StorageType { get; init; }

    public object? Config { get; init; }
}
