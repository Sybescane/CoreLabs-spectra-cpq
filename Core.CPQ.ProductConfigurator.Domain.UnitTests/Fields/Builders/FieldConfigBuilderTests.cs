using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.Builders;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Fields.Builders;

public class FieldConfigBuilderTests
{
    [Fact]
    public void TextFieldConfigBuilder_BuildsTextConfig()
    {
        var config = Assert.IsType<TextFieldConfig>(
            new TextFieldConfigBuilder()
                .WithDefaultValue("door")
                .WithMinLength(2)
                .WithMaxLength(20)
                .WithPlaceholder("Name")
                .Build());

        Assert.Equal(FieldType.Text, config.Type);
        Assert.Equal("door", config.DefaultValue);
        Assert.Equal(2, config.MinLength);
        Assert.Equal(20, config.MaxLength);
        Assert.Equal("Name", config.Placeholder);
    }

    [Fact]
    public void TextFieldConfigBuilder_WithNegativeMinLength_ThrowsArgumentOutOfRangeException()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TextFieldConfigBuilder().WithMinLength(-1));

        Assert.Equal("minLength", ex.ParamName);
    }

    [Fact]
    public void TextFieldConfigBuilder_WithNegativeMaxLength_ThrowsArgumentOutOfRangeException()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TextFieldConfigBuilder().WithMaxLength(-1));

        Assert.Equal("maxLength", ex.ParamName);
    }

    [Fact]
    public void TextFieldConfigBuilder_WithMinGreaterThanMax_ThrowsInvalidOperationException()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            new TextFieldConfigBuilder()
                .WithMinLength(10)
                .WithMaxLength(5)
                .Build());

        Assert.Equal("MinLength cannot be greater than MaxLength", ex.Message);
    }

    [Fact]
    public void NumberFieldConfigBuilder_BuildsNumberConfig()
    {
        var config = Assert.IsType<NumberFieldConfig>(
            new NumberFieldConfigBuilder()
                .DefaultValue(5)
                .MinValue(1)
                .MaxValue(10)
                .Unit("m2")
                .Build());

        Assert.Equal(FieldType.Number, config.Type);
        Assert.Equal(5, config.DefaultValue);
        Assert.Equal(1, config.MinValue);
        Assert.Equal(10, config.MaxValue);
        Assert.Equal("m2", config.Unit);
    }

    [Fact]
    public void NumberFieldConfigBuilder_WithMinGreaterThanMax_ThrowsInvalidOperationException()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            new NumberFieldConfigBuilder()
                .MinValue(10)
                .MaxValue(5)
                .Build());

        Assert.Equal("MinValue cannot be greater than MaxValue", ex.Message);
    }

    [Fact]
    public void NumberFieldConfigBuilder_WithDefaultLessThanMin_ThrowsInvalidOperationException()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            new NumberFieldConfigBuilder()
                .DefaultValue(0)
                .MinValue(1)
                .Build());

        Assert.Equal("DefaultValue cannot be less than MinValue", ex.Message);
    }

    [Fact]
    public void NumberFieldConfigBuilder_WithDefaultGreaterThanMax_ThrowsInvalidOperationException()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            new NumberFieldConfigBuilder()
                .DefaultValue(11)
                .MaxValue(10)
                .Build());

        Assert.Equal("DefaultValue cannot be greater than MaxValue", ex.Message);
    }

    [Fact]
    public void SelectFieldConfigBuilder_BuildsSelectConfig()
    {
        var config = Assert.IsType<SelectFieldConfig>(
            new SelectFieldConfigBuilder()
                .WithOptions(["A", "B"])
                .WithDefaultOption("B")
                .Build());

        Assert.Equal(FieldType.Select, config.Type);
        Assert.Equal(["A", "B"], config.Options);
        Assert.Equal("B", config.DefaultOption);
    }

    [Fact]
    public void SelectFieldConfigBuilder_WithNoOptions_ThrowsInvalidOperationException()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            new SelectFieldConfigBuilder().Build());

        Assert.Equal("Select field must contain at least one option", ex.Message);
    }

    [Fact]
    public void SelectFieldConfigBuilder_WithDefaultOptionOutsideOptions_ThrowsInvalidOperationException()
    {
        var ex = Assert.Throws<InvalidOperationException>(() =>
            new SelectFieldConfigBuilder()
                .AddOption("A")
                .WithDefaultOption("B")
                .Build());

        Assert.Equal("Default option must exist in options", ex.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SelectFieldConfigBuilder_AddOptionWithBlankOption_ThrowsArgumentException(string? option)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new SelectFieldConfigBuilder().AddOption(option!));

        Assert.Equal("option", ex.ParamName);
    }

    [Fact]
    public void SwitchFieldConfigBuilder_BuildsSwitchConfig()
    {
        var config = Assert.IsType<SwitchFieldConfig>(
            new SwitchFieldConfigBuilder()
                .WithDefault(true)
                .Build());

        Assert.Equal(FieldType.Switch, config.Type);
        Assert.True(config.DefaultValue);
    }

    [Fact]
    public void DateTimeFieldConfigBuilder_BuildsDateTimeConfig()
    {
        var config = Assert.IsType<DateTimeFieldConfig>(
            new DateTimeFieldConfigBuilder().Build());

        Assert.Equal(FieldType.Date, config.Type);
    }

    [Fact]
    public void UserFieldConfigBuilder_BuildsUserConfig()
    {
        var config = Assert.IsType<UserFieldConfig>(
            new UserFieldConfigBuilder().Build());

        Assert.Equal(FieldType.User, config.Type);
    }
}
