using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Schemas;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Fields.Validation;

public class FieldSchemaValidatorTests
{
    [Fact]
    public void DateTimeFieldSchemaValidator_WithValidConfig_DoesNotAddErrors()
    {
        var validator = new DateTimeFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new DateTimeFieldConfig()), "date", errors);

        Assert.Equal(FieldType.Date, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public void DateTimeFieldSchemaValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new DateTimeFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), "date", errors);

        Assert.Equal(["Field 'date' has invalid config type."], errors);
    }

    [Fact]
    public void NumberFieldSchemaValidator_WithValidConfig_DoesNotAddErrors()
    {
        var validator = new NumberFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new NumberFieldConfig
        {
            DefaultValue = 5,
            MinValue = 1,
            MaxValue = 10
        });

        validator.Validate(field, "number", errors);

        Assert.Equal(FieldType.Number, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public void NumberFieldSchemaValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new NumberFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), "number", errors);

        Assert.Equal(["Field 'number' has invalid config type."], errors);
    }

    [Fact]
    public void NumberFieldSchemaValidator_WithMinGreaterThanMax_AddsError()
    {
        var validator = new NumberFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new NumberFieldConfig
        {
            MinValue = 10,
            MaxValue = 1
        });

        validator.Validate(field, "number", errors);

        Assert.Equal(["Field 'number': MinValue > MaxValue."], errors);
    }

    [Fact]
    public void NumberFieldSchemaValidator_WithDefaultLessThanMin_AddsError()
    {
        var validator = new NumberFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new NumberFieldConfig
        {
            DefaultValue = 0,
            MinValue = 1
        });

        validator.Validate(field, "number", errors);

        Assert.Equal(["Field 'number': DefaultValue < MinValue."], errors);
    }

    [Fact]
    public void NumberFieldSchemaValidator_WithDefaultGreaterThanMax_AddsError()
    {
        var validator = new NumberFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new NumberFieldConfig
        {
            DefaultValue = 11,
            MaxValue = 10
        });

        validator.Validate(field, "number", errors);

        Assert.Equal(["Field 'number': DefaultValue > MaxValue."], errors);
    }

    [Fact]
    public void NumberFieldSchemaValidator_WithMultipleErrors_AddsAllErrors()
    {
        var validator = new NumberFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new NumberFieldConfig
        {
            DefaultValue = 5,
            MinValue = 10,
            MaxValue = 1
        });

        validator.Validate(field, "number", errors);

        Assert.Equal(
            [
                "Field 'number': MinValue > MaxValue.",
                "Field 'number': DefaultValue < MinValue.",
                "Field 'number': DefaultValue > MaxValue."
            ],
            errors);
    }

    [Fact]
    public void SelectFieldSchemaValidator_WithValidConfig_DoesNotAddErrors()
    {
        var validator = new SelectFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new SelectFieldConfig
        {
            Options = ["A", "B"],
            DefaultOption = "A"
        });

        validator.Validate(field, "select", errors);

        Assert.Equal(FieldType.Select, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public void SelectFieldSchemaValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new SelectFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), "select", errors);

        Assert.Equal(["Field 'select' has invalid config type."], errors);
    }

    [Fact]
    public void SelectFieldSchemaValidator_WithoutOptions_AddsError()
    {
        var validator = new SelectFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new SelectFieldConfig()), "select", errors);

        Assert.Equal(["'select': нет options"], errors);
    }

    [Fact]
    public void SelectFieldSchemaValidator_WithDefaultOutsideOptions_AddsError()
    {
        var validator = new SelectFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new SelectFieldConfig
        {
            Options = ["A"],
            DefaultOption = "B"
        });

        validator.Validate(field, "select", errors);

        Assert.Equal(["DefaultOption не в Options"], errors);
    }

    [Fact]
    public void SwitchFieldSchemaValidator_WithValidConfig_DoesNotAddErrors()
    {
        var validator = new SwitchFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new SwitchFieldConfig()), "switch", errors);

        Assert.Equal(FieldType.Switch, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public void SwitchFieldSchemaValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new SwitchFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), "switch", errors);

        Assert.Equal(["Field 'switch' has invalid config type."], errors);
    }

    [Fact]
    public void TextFieldSchemaValidator_WithValidConfig_DoesNotAddErrors()
    {
        var validator = new TextFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new TextFieldConfig
        {
            MinLength = 1,
            MaxLength = 10
        });

        validator.Validate(field, "text", errors);

        Assert.Equal(FieldType.Text, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public void TextFieldSchemaValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new TextFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new NumberFieldConfig()), "text", errors);

        Assert.Equal(["Field 'text' has invalid config type."], errors);
    }

    [Fact]
    public void TextFieldSchemaValidator_WithMinLengthGreaterThanMaxLength_AddsError()
    {
        var validator = new TextFieldSchemaValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new TextFieldConfig
        {
            MinLength = 10,
            MaxLength = 1
        });

        validator.Validate(field, "text", errors);

        Assert.Equal(["'text': MinLength > MaxLength"], errors);
    }

    [Fact]
    public void UserFieldSchemaValidator_WithValidConfig_DoesNotAddErrors()
    {
        var validator = new UserFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new UserFieldConfig()), "user", errors);

        Assert.Equal(FieldType.User, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public void UserFieldSchemaValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new UserFieldSchemaValidator();
        var errors = new List<string>();

        validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), "user", errors);

        Assert.Equal(["Field 'user' has invalid config type."], errors);
    }

}
