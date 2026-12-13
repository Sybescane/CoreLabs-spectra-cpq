namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;

public interface IFieldSchemaValidator
{
    FieldType Type { get; }

    void Validate(
        FieldDefinition field,
        string path,
        List<string> errors);
}
