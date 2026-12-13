using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Application.Models;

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

    public FieldType Type { get; init; }

    public FieldStorageTypeDto StorageType { get; init; }

    public FieldConfig Config { get; init; } = null!;
}
