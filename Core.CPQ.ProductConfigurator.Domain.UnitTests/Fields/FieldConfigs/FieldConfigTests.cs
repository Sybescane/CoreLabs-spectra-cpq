using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Fields.FieldConfigs;

public class FieldConfigTests
{
    [Fact]
    public void DateTimeFieldConfig_ReturnsDateLogicalType()
    {
        var config = new DateTimeFieldConfig();

        Assert.Equal(FieldType.Date, config.Type);
    }

    [Fact]
    public void DateTimeFieldConfig_GetDefaultValue_ReturnsUtcDateTimeCloseToNow()
    {
        var before = DateTime.UtcNow;
        var config = new DateTimeFieldConfig();

        var value = Assert.IsType<DateTime>(config.GetDefaultValue());

        Assert.True(value >= before);
        Assert.True(value <= DateTime.UtcNow);
    }

    [Fact]
    public void NumberFieldConfig_ReturnsNumberLogicalType()
    {
        var config = new NumberFieldConfig();

        Assert.Equal(FieldType.Number, config.Type);
    }

    [Fact]
    public void NumberFieldConfig_GetDefaultValue_ReturnsConfiguredDefaultValue()
    {
        var config = new NumberFieldConfig
        {
            DefaultValue = 12.5,
            MinValue = 1,
            MaxValue = 20,
            Unit = "m2"
        };

        Assert.Equal(12.5, config.GetDefaultValue());
        Assert.Equal(1, config.MinValue);
        Assert.Equal(20, config.MaxValue);
        Assert.Equal("m2", config.Unit);
    }

    [Fact]
    public void NumberFieldConfig_GetDefaultValue_WithoutDefaultValue_ReturnsNull()
    {
        var config = new NumberFieldConfig();

        Assert.Null(config.GetDefaultValue());
    }

    [Fact]
    public void SelectFieldConfig_ReturnsSelectLogicalType()
    {
        var config = new SelectFieldConfig();

        Assert.Equal(FieldType.Select, config.Type);
    }

    [Fact]
    public void SelectFieldConfig_GetDefaultValue_WithDefaultOption_ReturnsDefaultOption()
    {
        var config = new SelectFieldConfig
        {
            Options = ["A", "B"],
            DefaultOption = "B"
        };

        Assert.Equal("B", config.GetDefaultValue());
    }

    [Fact]
    public void SelectFieldConfig_GetDefaultValue_WithoutDefaultOption_ReturnsFirstOption()
    {
        var config = new SelectFieldConfig
        {
            Options = ["A", "B"]
        };

        Assert.Equal("A", config.GetDefaultValue());
    }

    [Fact]
    public void SelectFieldConfig_GetDefaultValue_WithoutOptions_ReturnsNull()
    {
        var config = new SelectFieldConfig();

        Assert.Null(config.GetDefaultValue());
    }

    [Fact]
    public void SwitchFieldConfig_ReturnsSwitchLogicalType()
    {
        var config = new SwitchFieldConfig();

        Assert.Equal(FieldType.Switch, config.Type);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SwitchFieldConfig_GetDefaultValue_WithDefaultValue_ReturnsDefaultValue(bool defaultValue)
    {
        var config = new SwitchFieldConfig
        {
            DefaultValue = defaultValue
        };

        Assert.Equal(defaultValue, config.GetDefaultValue());
    }

    [Fact]
    public void SwitchFieldConfig_GetDefaultValue_WithoutDefaultValue_ReturnsFalse()
    {
        var config = new SwitchFieldConfig();

        Assert.Equal(false, config.GetDefaultValue());
    }

    [Fact]
    public void TextFieldConfig_ReturnsTextLogicalType()
    {
        var config = new TextFieldConfig();

        Assert.Equal(FieldType.Text, config.Type);
    }

    [Fact]
    public void TextFieldConfig_GetDefaultValue_ReturnsConfiguredDefaultValue()
    {
        var config = new TextFieldConfig
        {
            DefaultValue = "door",
            MinLength = 2,
            MaxLength = 20,
            Placeholder = "Name"
        };

        Assert.Equal("door", config.GetDefaultValue());
        Assert.Equal(2, config.MinLength);
        Assert.Equal(20, config.MaxLength);
        Assert.Equal("Name", config.Placeholder);
    }

    [Fact]
    public void TextFieldConfig_GetDefaultValue_WithoutDefaultValue_ReturnsNull()
    {
        var config = new TextFieldConfig();

        Assert.Null(config.GetDefaultValue());
    }

    [Fact]
    public void UserFieldConfig_ReturnsUserLogicalType()
    {
        var config = new UserFieldConfig();

        Assert.Equal(FieldType.User, config.Type);
    }

    [Fact]
    public void UserFieldConfig_GetDefaultValue_ReturnsNull()
    {
        var config = new UserFieldConfig();

        Assert.Null(config.GetDefaultValue());
    }
}
