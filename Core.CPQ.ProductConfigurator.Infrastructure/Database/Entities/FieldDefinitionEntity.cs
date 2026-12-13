using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Domain.Fields;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public abstract class FieldDefinitionEntity : Entity
{
    public required string Key { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public bool IsRequired { get; set; }

    public FieldType Type { get; set; }

    public FieldStorageType StorageType { get; set; }

    public required string ConfigJson { get; set; }

    public int Order { get; set; }
}
