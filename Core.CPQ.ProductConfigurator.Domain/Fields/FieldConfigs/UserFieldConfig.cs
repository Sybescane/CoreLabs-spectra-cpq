namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

public sealed class UserFieldConfig : FieldConfig
{
    public override FieldType Type => FieldType.User;

    public override object? GetDefaultValue() => null;
}