using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Builders;

public class DateTimeFieldConfigBuilder : FieldConfigBuilderBase
{
    private readonly DateTimeFieldConfig _config = new();
    
    public override FieldConfig Build() => _config;
}