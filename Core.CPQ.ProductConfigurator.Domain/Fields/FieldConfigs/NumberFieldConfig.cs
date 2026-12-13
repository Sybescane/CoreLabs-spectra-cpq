namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

public sealed class NumberFieldConfig : FieldConfig
{
    public override FieldType Type => FieldType.Number;

    public double? DefaultValue { get; init; }

    public double? MinValue { get; init; }

    public double? MaxValue { get; init; }

    public string? Unit { get; init; }

    public override object? GetDefaultValue() => DefaultValue;
}