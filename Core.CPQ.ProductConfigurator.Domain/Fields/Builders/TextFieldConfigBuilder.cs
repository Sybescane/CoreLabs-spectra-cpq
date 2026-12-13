using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Builders;

public class TextFieldConfigBuilder : FieldConfigBuilderBase
{
    private string? _defaultValue;

    private int? _maxLength;

    private int? _minLength;

    private string? _placeholder;

    public override FieldConfig Build()
    {
        if (_minLength.HasValue &&
            _maxLength.HasValue &&
            _minLength > _maxLength)
        {
            throw new InvalidOperationException(
                "MinLength cannot be greater than MaxLength");
        }

        return new TextFieldConfig
        {
            DefaultValue = _defaultValue,
            MinLength = _minLength,
            MaxLength = _maxLength,
            Placeholder = _placeholder
        };
    }

    public TextFieldConfigBuilder WithMinLength(int minLength)
    {
        if (minLength < 0)
            throw new ArgumentOutOfRangeException(nameof(minLength));

        _minLength = minLength;

        return this;
    }

    public TextFieldConfigBuilder WithMaxLength(int maxLength)
    {
        if (maxLength < 0)
            throw new ArgumentOutOfRangeException(nameof(maxLength));

        _maxLength = maxLength;

        return this;
    }

    public TextFieldConfigBuilder WithDefaultValue(string defaultValue)
    {
        _defaultValue = defaultValue;

        return this;
    }

    public TextFieldConfigBuilder WithPlaceholder(string placeholder)
    {
        _placeholder = placeholder;

        return this;
    }
}