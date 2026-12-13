using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

public sealed class SwitchFieldValueValidator : FieldValueValidatorBase<SwitchFieldConfig>
{
    public override FieldType Type => FieldType.Switch;

    protected override ValueTask Validate(
        FieldDefinition field,
        SwitchFieldConfig config,
        object? value,
        string path,
        List<string> errors)
    {
        if (value is null)
        {
            if (field.IsRequired)
                errors.Add($"Field '{path}' is required.");

            return ValueTask.CompletedTask;
        }

        if (value is not bool && !bool.TryParse(value.ToString(), out _))
            errors.Add($"Field '{path}' must be a boolean.");

        return ValueTask.CompletedTask;
    }
}
