using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

public abstract class FieldValueValidatorBase<TConfig>
    : IFieldValueValidator
    where TConfig : FieldConfig
{
    public abstract FieldType Type { get; }

    public async ValueTask Validate(
        FieldDefinition field,
        object? value,
        string path,
        List<string> errors)
    {
        if (field.Config is not TConfig typed)
        {
            errors.Add(
                $"Field '{path}' has invalid config type.");

            return;
        }

        await Validate(
            field,
            typed,
            value,
            path,
            errors);
    }

    protected abstract ValueTask Validate(
        FieldDefinition field,
        TConfig config,
        object? value,
        string path,
        List<string> errors);
}
