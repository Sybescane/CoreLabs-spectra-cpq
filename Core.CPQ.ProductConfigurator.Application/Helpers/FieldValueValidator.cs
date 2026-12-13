using System.ComponentModel.DataAnnotations;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;

namespace Core.CPQ.ProductConfigurator.Application.Helpers;

internal sealed class FieldValueValidator(
    FieldConfigValidatorRegistry fieldConfigValidatorRegistry)
{
    public async ValueTask ValidateAsync(
        FieldDefinition field,
        object? value)
    {
        var validator = fieldConfigValidatorRegistry.GetValue(field.Type);
        var errors = new List<string>();

        await validator.Validate(field, value, field.Key, errors);

        if (errors.Count != 0)
            throw new ValidationException(string.Join(", ", errors));
    }
}
