using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;

public class DateTimeFieldSchemaValidator : FieldSchemaValidatorBase<DateTimeFieldConfig>
{
    public override FieldType Type => FieldType.Date;
    protected override void Validate(FieldDefinition field, DateTimeFieldConfig config, string path, List<string> errors)
    {
        
    }
}
