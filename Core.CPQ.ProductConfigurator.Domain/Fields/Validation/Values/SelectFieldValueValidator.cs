using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

public class SelectFieldValueValidator : FieldValueValidatorBase<SelectFieldConfig>
{
    public override FieldType Type => FieldType.Select;

    protected override ValueTask Validate(
        FieldDefinition field,
        SelectFieldConfig config,
        object? value,
        string path,
        List<string> errors)
    {
        if (value is null)
        {
            if (field.IsRequired)
                errors.Add($"'{path}' обязательно");
            return ValueTask.CompletedTask;
        }

        var str = value.ToString();

        if (!config.Options.Contains(str))
        {
            errors.Add($"'{path}' не входит в options");
        }

        return ValueTask.CompletedTask;
    }
}
