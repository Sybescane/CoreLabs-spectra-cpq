using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

public sealed class NumberFieldValueValidator : FieldValueValidatorBase<NumberFieldConfig>
{
    public override FieldType Type => FieldType.Number;

    protected override ValueTask Validate(
        FieldDefinition field,
        NumberFieldConfig config,
        object? value,
        string path,
        List<string> errors)
    {
        if (value is null)
        {
            if (field.IsRequired)
            {
                errors.Add(
                    $"Field '{path}' is required.");
            }

            return ValueTask.CompletedTask;
        }

        if (!double.TryParse(value.ToString(), out var number))
        {
            errors.Add(
                $"Field '{path}' must be a number.");

            return ValueTask.CompletedTask;
        }

        if (config.MinValue.HasValue &&
            number < config.MinValue.Value)
        {
            errors.Add(
                $"Field '{path}' is less than MinValue.");
        }

        if (config.MaxValue.HasValue &&
            number > config.MaxValue.Value)
        {
            errors.Add(
                $"Field '{path}' is greater than MaxValue.");
        }

        return ValueTask.CompletedTask;
    }
}
