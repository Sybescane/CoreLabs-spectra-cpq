namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

public sealed class SelectFieldConfig : FieldConfig
{
    public override FieldType Type => FieldType.Select;

    public IReadOnlyCollection<string> Options { get; init; } = [];

    public string? DefaultOption { get; init; }

    public override object? GetDefaultValue()
    {
        return DefaultOption ?? Options.FirstOrDefault();
    }
}