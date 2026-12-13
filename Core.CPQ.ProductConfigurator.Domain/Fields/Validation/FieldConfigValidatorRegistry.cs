using Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation;

public sealed class FieldConfigValidatorRegistry
{
    private readonly IReadOnlyDictionary<FieldType, IFieldValueValidator> _valueValidators;
    private readonly IReadOnlyDictionary<FieldType, IFieldSchemaValidator> _schemaValidators;

    public FieldConfigValidatorRegistry(
        IEnumerable<IFieldValueValidator> valueValidators,
        IEnumerable<IFieldSchemaValidator> schemaValidators)
    {
        _valueValidators = ToDictionary(valueValidators);
        _schemaValidators = ToDictionary(schemaValidators);
    }

    public IFieldValueValidator GetValue(FieldType fieldType)
    {
        if (!_valueValidators.TryGetValue(fieldType, out var validator))
        {
            throw new NotSupportedException(
                $"No value validator registered for field type '{fieldType}'.");
        }

        return validator;
    }

    public IFieldSchemaValidator GetSchema(FieldType fieldType)
    {
        if (!_schemaValidators.TryGetValue(fieldType, out var validator))
        {
            throw new NotSupportedException(
                $"No schema validator registered for field type '{fieldType}'.");
        }

        return validator;
    }

    private static IReadOnlyDictionary<FieldType, TValidator> ToDictionary<TValidator>(
        IEnumerable<TValidator> validators)
        where TValidator : class
    {
        var dict = new Dictionary<FieldType, TValidator>();

        foreach (var validator in validators)
        {
            var logicalType = validator switch
            {
                IFieldValueValidator valueValidator => valueValidator.Type,
                IFieldSchemaValidator schemaValidator => schemaValidator.Type,
                _ => throw new InvalidOperationException(
                    $"Unsupported validator type '{typeof(TValidator).Name}'.")
            };

            if (!dict.TryAdd(logicalType, validator))
            {
                throw new InvalidOperationException(
                    $"Duplicate validator for field type '{logicalType}'.");
            }
        }

        return dict;
    }
}
