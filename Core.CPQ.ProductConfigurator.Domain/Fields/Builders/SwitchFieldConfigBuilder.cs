using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Builders;

public class SwitchFieldConfigBuilder : FieldConfigBuilderBase
{
    private readonly SwitchFieldConfig _config = new();

    public override FieldConfig Build()
    {
        return _config;
    }

    public SwitchFieldConfigBuilder WithDefault(bool defaultValue)
    {
        _config.DefaultValue = defaultValue;

        return this;
    }
}