namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

public sealed class TextFieldConfig : FieldConfig
{
    public override FieldType Type => FieldType.Text;

    public string? DefaultValue { get; init; }

    public int? MaxLength { get; init; }

    public int? MinLength { get; init; }

    public string? Placeholder { get; init; }

    public override object? GetDefaultValue() => DefaultValue;
}