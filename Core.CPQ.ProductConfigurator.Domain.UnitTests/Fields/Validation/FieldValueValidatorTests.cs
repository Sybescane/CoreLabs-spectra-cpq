using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation.Values;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Fields.Validation;

public class FieldValueValidatorTests
{
    [Fact]
    public async Task DateTimeFieldValueValidator_WithValidConfig_DoesNotAddErrors()
    {
        var validator = new DateTimeFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new DateTimeFieldConfig()), DateTime.UtcNow, "date", errors);

        Assert.Equal(FieldType.Date, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task DateTimeFieldValueValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new DateTimeFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), DateTime.UtcNow, "date", errors);

        Assert.Equal(["Field 'date' has invalid config type."], errors);
    }

    [Fact]
    public async Task NumberFieldValueValidator_WithValidNumber_DoesNotAddErrors()
    {
        var validator = new NumberFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new NumberFieldConfig
        {
            MinValue = 1,
            MaxValue = 10
        });

        await validator.Validate(field, 5, "number", errors);

        Assert.Equal(FieldType.Number, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task NumberFieldValueValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new NumberFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), 5, "number", errors);

        Assert.Equal(["Field 'number' has invalid config type."], errors);
    }

    [Fact]
    public async Task NumberFieldValueValidator_WithNullRequiredValue_AddsError()
    {
        var validator = new NumberFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new NumberFieldConfig(), isRequired: true), null, "number", errors);

        Assert.Equal(["Field 'number' is required."], errors);
    }

    [Fact]
    public async Task NumberFieldValueValidator_WithNullOptionalValue_DoesNotAddErrors()
    {
        var validator = new NumberFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new NumberFieldConfig()), null, "number", errors);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task NumberFieldValueValidator_WithNotNumericValue_AddsError()
    {
        var validator = new NumberFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new NumberFieldConfig()), "abc", "number", errors);

        Assert.Equal(["Field 'number' must be a number."], errors);
    }

    [Fact]
    public async Task NumberFieldValueValidator_WithValueLessThanMin_AddsError()
    {
        var validator = new NumberFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new NumberFieldConfig { MinValue = 5 });

        await validator.Validate(field, 4, "number", errors);

        Assert.Equal(["Field 'number' is less than MinValue."], errors);
    }

    [Fact]
    public async Task NumberFieldValueValidator_WithValueGreaterThanMax_AddsError()
    {
        var validator = new NumberFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new NumberFieldConfig { MaxValue = 5 });

        await validator.Validate(field, 6, "number", errors);

        Assert.Equal(["Field 'number' is greater than MaxValue."], errors);
    }

    [Fact]
    public async Task SelectFieldValueValidator_WithValidOption_DoesNotAddErrors()
    {
        var validator = new SelectFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new SelectFieldConfig { Options = ["A", "B"] });

        await validator.Validate(field, "A", "select", errors);

        Assert.Equal(FieldType.Select, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task SelectFieldValueValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new SelectFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), "A", "select", errors);

        Assert.Equal(["Field 'select' has invalid config type."], errors);
    }

    [Fact]
    public async Task SelectFieldValueValidator_WithNullRequiredValue_AddsError()
    {
        var validator = new SelectFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new SelectFieldConfig { Options = ["A"] }, isRequired: true);

        await validator.Validate(field, null, "select", errors);

        Assert.Equal(["'select' обязательно"], errors);
    }

    [Fact]
    public async Task SelectFieldValueValidator_WithNullOptionalValue_DoesNotAddErrors()
    {
        var validator = new SelectFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new SelectFieldConfig { Options = ["A"] });

        await validator.Validate(field, null, "select", errors);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task SelectFieldValueValidator_WithValueOutsideOptions_AddsError()
    {
        var validator = new SelectFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new SelectFieldConfig { Options = ["A"] });

        await validator.Validate(field, "B", "select", errors);

        Assert.Equal(["'select' не входит в options"], errors);
    }

    [Fact]
    public async Task SwitchFieldValueValidator_WithBoolValue_DoesNotAddErrors()
    {
        var validator = new SwitchFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new SwitchFieldConfig()), true, "switch", errors);

        Assert.Equal(FieldType.Switch, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task SwitchFieldValueValidator_WithParsableBoolString_DoesNotAddErrors()
    {
        var validator = new SwitchFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new SwitchFieldConfig()), "true", "switch", errors);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task SwitchFieldValueValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new SwitchFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), true, "switch", errors);

        Assert.Equal(["Field 'switch' has invalid config type."], errors);
    }

    [Fact]
    public async Task SwitchFieldValueValidator_WithNullRequiredValue_AddsError()
    {
        var validator = new SwitchFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new SwitchFieldConfig(), isRequired: true), null, "switch", errors);

        Assert.Equal(["Field 'switch' is required."], errors);
    }

    [Fact]
    public async Task SwitchFieldValueValidator_WithNullOptionalValue_DoesNotAddErrors()
    {
        var validator = new SwitchFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new SwitchFieldConfig()), null, "switch", errors);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task SwitchFieldValueValidator_WithNotBoolValue_AddsError()
    {
        var validator = new SwitchFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new SwitchFieldConfig()), "yes", "switch", errors);

        Assert.Equal(["Field 'switch' must be a boolean."], errors);
    }

    [Fact]
    public async Task TextFieldValueValidator_WithValidValue_DoesNotAddErrors()
    {
        var validator = new TextFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new TextFieldConfig
        {
            MinLength = 2,
            MaxLength = 10
        });

        await validator.Validate(field, "text", "text", errors);

        Assert.Equal(FieldType.Text, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task TextFieldValueValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new TextFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new NumberFieldConfig()), "text", "text", errors);

        Assert.Equal(["Field 'text' has invalid config type."], errors);
    }

    [Fact]
    public async Task TextFieldValueValidator_WithNullRequiredValue_AddsError()
    {
        var validator = new TextFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig(), isRequired: true), null, "text", errors);

        Assert.Equal(["Поле 'text' обязательно."], errors);
    }

    [Fact]
    public async Task TextFieldValueValidator_WithNullOptionalValue_DoesNotAddErrors()
    {
        var validator = new TextFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), null, "text", errors);

        Assert.Empty(errors);
    }

    [Fact]
    public async Task TextFieldValueValidator_WithEmptyString_AddsError()
    {
        var validator = new TextFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), "", "text", errors);

        Assert.Equal(["Поле 'text' должно быть строкой."], errors);
    }

    [Fact]
    public async Task TextFieldValueValidator_WithValueShorterThanMin_AddsError()
    {
        var validator = new TextFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new TextFieldConfig { MinLength = 3 });

        await validator.Validate(field, "ab", "text", errors);

        Assert.Equal(["'text' слишком короткое"], errors);
    }

    [Fact]
    public async Task TextFieldValueValidator_WithValueLongerThanMax_AddsError()
    {
        var validator = new TextFieldValueValidator();
        var errors = new List<string>();
        var field = DomainTestData.FieldDefinition(new TextFieldConfig { MaxLength = 3 });

        await validator.Validate(field, "abcd", "text", errors);

        Assert.Equal(["'text' слишком длинное"], errors);
    }

    [Fact]
    public async Task UserFieldValueValidator_WithAnyValue_DoesNotAddErrors()
    {
        var validator = new UserFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new UserFieldConfig()), TestIds.MembershipId, "user", errors);

        Assert.Equal(FieldType.User, validator.Type);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task UserFieldValueValidator_WithInvalidConfigType_AddsError()
    {
        var validator = new UserFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new TextFieldConfig()), TestIds.MembershipId, "user", errors);

        Assert.Equal(["Field 'user' has invalid config type."], errors);
    }

    [Fact]
    public async Task UserFieldValueValidator_WithNullRequiredValue_AddsError()
    {
        var validator = new UserFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new UserFieldConfig(), isRequired: true), null, "user", errors);

        Assert.Equal(["'user' обязательно"], errors);
    }

    [Fact]
    public async Task UserFieldValueValidator_WithNullOptionalValue_DoesNotAddErrors()
    {
        var validator = new UserFieldValueValidator();
        var errors = new List<string>();

        await validator.Validate(DomainTestData.FieldDefinition(new UserFieldConfig()), null, "user", errors);

        Assert.Empty(errors);
    }

}
