using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Builders;

public class NumberFieldConfigBuilder : FieldConfigBuilderBase
{
    private double? _defaultValue;

    private double? _minValue;

    private double? _maxValue;

    private string? _unit;

    public NumberFieldConfigBuilder DefaultValue(double value)
    {
        _defaultValue = value;
        return this;
    }

    public NumberFieldConfigBuilder MinValue(double value)
    {
        _minValue = value;
        return this;
    }

    public NumberFieldConfigBuilder MaxValue(double value)
    {
        _maxValue = value;
        return this;
    }

    public NumberFieldConfigBuilder Unit(string unit)
    {
        _unit = unit;
        return this;
    }

    public override FieldConfig Build()
    {
        if (_minValue > _maxValue)
        {
            throw new InvalidOperationException(
                "MinValue cannot be greater than MaxValue");
        }

        if (_defaultValue < _minValue)
        {
            throw new InvalidOperationException(
                "DefaultValue cannot be less than MinValue");
        }

        if (_defaultValue > _maxValue)
        {
            throw new InvalidOperationException(
                "DefaultValue cannot be greater than MaxValue");
        }

        return new NumberFieldConfig
        {
            DefaultValue = _defaultValue,
            MinValue = _minValue,
            MaxValue = _maxValue,
            Unit = _unit
        };
    }
}