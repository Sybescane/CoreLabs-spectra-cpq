using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;

public class SelectFieldSchemaValidator : FieldSchemaValidatorBase<SelectFieldConfig>
{
    public override FieldType Type => FieldType.Select;

    protected override void Validate(
        FieldDefinition field,
        SelectFieldConfig config,
        string path,
        List<string> errors)
    {
        if (config.Options.Count == 0)
            errors.Add($"'{path}': нет options");

        if (config.DefaultOption != null &&
            !config.Options.Contains(config.DefaultOption))
        {
            errors.Add($"DefaultOption не в Options");
        }
    }
}
