using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;

public abstract class FieldSchemaValidatorBase<TConfig>
    : IFieldSchemaValidator
    where TConfig : FieldConfig
{
    public abstract FieldType Type { get; }

    public void Validate(
        FieldDefinition field,
        string path,
        List<string> errors)
    {
        if (field.Config is not TConfig typed)
        {
            errors.Add(
                $"Field '{path}' has invalid config type.");

            return;
        }

        Validate(field, typed, path, errors);
    }

    protected abstract void Validate(
        FieldDefinition field,
        TConfig config,
        string path,
        List<string> errors);
}