using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

public class UserFieldValueValidator : FieldValueValidatorBase<UserFieldConfig>
{
    public override FieldType Type => FieldType.User;

    protected override ValueTask Validate(
        FieldDefinition field,
        UserFieldConfig config,
        object? value,
        string path,
        List<string> errors)
    {
        if (value is null)
        {
            if (field.IsRequired)
            {
                errors.Add($"'{path}' обязательно");
            }
        }

        return ValueTask.CompletedTask;
    }
}
