using System.ComponentModel.DataAnnotations;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation;

public sealed class FieldSchemaValidator(FieldConfigValidatorRegistry validatorRegistry)
{
    public void Validate(IEnumerable<FieldDefinition> fields)
    {
        var errors = new List<string>();

        foreach (var field in fields)
        {
            var validator = validatorRegistry.GetSchema(field.Type);
            validator.Validate(field, field.Key, errors);
        }

        if (errors.Count != 0)
            throw new ValidationException(string.Join("; ", errors));
    }
}
