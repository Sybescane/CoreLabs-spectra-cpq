using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;

public class UserFieldSchemaValidator : FieldSchemaValidatorBase<UserFieldConfig>
{
    public override FieldType Type => FieldType.User;

    protected override void Validate(
        FieldDefinition field,
        UserFieldConfig config,
        string path,
        List<string> errors)
    {
        
    }
}
