using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;

public class TextFieldSchemaValidator : FieldSchemaValidatorBase<TextFieldConfig>
{
    public override FieldType Type => FieldType.Text;

    protected override void Validate(
        FieldDefinition field,
        TextFieldConfig config,
        string path,
        List<string> errors)
    {
        if (config.MinLength > config.MaxLength)
            errors.Add($"'{path}': MinLength > MaxLength");
    }
}
