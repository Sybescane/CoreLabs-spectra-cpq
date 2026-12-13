namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

public interface IFieldValueValidator
{
    FieldType Type { get; }

    ValueTask Validate(
        FieldDefinition field,
        object? value,
        string path,
        List<string> errors);
}
