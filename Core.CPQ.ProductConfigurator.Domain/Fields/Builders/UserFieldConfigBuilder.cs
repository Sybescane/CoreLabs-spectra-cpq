
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Builders;

public class UserFieldConfigBuilder : FieldConfigBuilderBase
{
    private readonly UserFieldConfig _config = new();

    public override FieldConfig Build()
    {
        return _config;
    }
}