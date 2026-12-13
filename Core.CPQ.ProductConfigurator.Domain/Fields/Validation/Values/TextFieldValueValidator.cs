using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

public class TextFieldValueValidator : FieldValueValidatorBase<TextFieldConfig>
{
    public override FieldType Type => FieldType.Text;

    protected override ValueTask Validate(
        FieldDefinition field,
        TextFieldConfig config,
        object? value,
        string path,
        List<string> errors)
    {
        if (value is null)
        {
            if (field.IsRequired)
                errors.Add($"Поле '{path}' обязательно.");
            return ValueTask.CompletedTask;
        }

        var str = value.ToString();

        if (string.IsNullOrEmpty(str))
        {
            errors.Add($"Поле '{path}' должно быть строкой.");
            return ValueTask.CompletedTask;
        }

        var len = str.Length;

        if (config.MinLength.HasValue && len < config.MinLength)
            errors.Add($"'{path}' слишком короткое");

        if (config.MaxLength.HasValue && len > config.MaxLength)
            errors.Add($"'{path}' слишком длинное");

        return ValueTask.CompletedTask;
    }
}
