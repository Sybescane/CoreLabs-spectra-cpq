using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;

public sealed class SwitchFieldSchemaValidator : FieldSchemaValidatorBase<SwitchFieldConfig>
{
    public override FieldType Type => FieldType.Switch;

    protected override void Validate(
        FieldDefinition field,
        SwitchFieldConfig config,
        string path,
        List<string> errors)
    {
    }
}
