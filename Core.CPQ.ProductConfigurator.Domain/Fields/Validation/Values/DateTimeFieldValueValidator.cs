using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;

public class DateTimeFieldValueValidator : FieldValueValidatorBase<DateTimeFieldConfig>
{
    public override FieldType Type => FieldType.Date;

    protected override ValueTask Validate(FieldDefinition field, DateTimeFieldConfig config, object? value, string path, List<string> errors)
    {
        return ValueTask.CompletedTask;
    }
}
