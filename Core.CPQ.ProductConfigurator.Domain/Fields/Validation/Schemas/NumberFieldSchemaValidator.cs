using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;

public sealed class NumberFieldSchemaValidator
    : FieldSchemaValidatorBase<NumberFieldConfig>
{
    public override FieldType Type => FieldType.Number;

    protected override void Validate(
        FieldDefinition field,
        NumberFieldConfig config,
        string path,
        List<string> errors)
    {
        if (config.MinValue.HasValue &&
            config.MaxValue.HasValue &&
            config.MinValue > config.MaxValue)
        {
            errors.Add(
                $"Field '{path}': MinValue > MaxValue.");
        }

        if (config.DefaultValue.HasValue)
        {
            if (config.MinValue.HasValue &&
                config.DefaultValue < config.MinValue)
            {
                errors.Add(
                    $"Field '{path}': DefaultValue < MinValue.");
            }

            if (config.MaxValue.HasValue &&
                config.DefaultValue > config.MaxValue)
            {
                errors.Add(
                    $"Field '{path}': DefaultValue > MaxValue.");
            }
        }
    }
}
