using System.Text.Json;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Fields;

public class FieldValueTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<FieldValue>();
    }

    [Fact]
    public void Create_WithValidValues_CreatesFieldValue()
    {
        var value = FieldValue.Create(
            TestIds.CompanyId,
            FieldValueOwnerType.Product,
            TestIds.ProductId,
            TestIds.FieldId,
            TestIds.FormId);

        Assert.NotEqual(Guid.Empty, value.Id);
        Assert.Equal(TestIds.CompanyId, value.CompanyId);
        Assert.Equal(FieldValueOwnerType.Product, value.OwnerType);
        Assert.Equal(TestIds.ProductId, value.OwnerId);
        Assert.Equal(TestIds.FieldId, value.FieldId);
        Assert.Equal(TestIds.FormId, value.FormId);
    }

    [Fact]
    public void CreateWithDefaultValue_CreatesFieldValueAndAppliesDefaultValue()
    {
        var field = DomainTestData.FieldDefinition(
            key: "width",
            name: "Width",
            isRequired: false,
            config: new NumberFieldConfig { DefaultValue = 12.5 });

        var value = FieldValue.CreateWithDefaultValue(
            TestIds.CompanyId,
            FieldValueOwnerType.Order,
            TestIds.OrderId,
            field,
            TestIds.FormId);

        Assert.Equal(field.Id, value.FieldId);
        Assert.Equal(12.5, value.ValueNumber);
        Assert.Equal(12.5, value.GetValue());
    }

    [Fact]
    public void Create_WithEmptyCompanyId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            FieldValue.Create(
                Guid.Empty,
                FieldValueOwnerType.Product,
                TestIds.ProductId,
                TestIds.FieldId));

        Assert.Equal("companyId", ex.ParamName);
    }

    [Fact]
    public void Create_WithEmptyOwnerId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            FieldValue.Create(
                TestIds.CompanyId,
                FieldValueOwnerType.Product,
                Guid.Empty,
                TestIds.FieldId));

        Assert.Equal("ownerId", ex.ParamName);
    }

    [Fact]
    public void Create_WithEmptyFieldId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            FieldValue.Create(
                TestIds.CompanyId,
                FieldValueOwnerType.Product,
                TestIds.ProductId,
                Guid.Empty));

        Assert.Equal("fieldId", ex.ParamName);
    }

    [Fact]
    public void Restore_WithRawValues_RestoresAllValues()
    {
        var field = CreateFieldDefinition();
        var dateTime = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var guid = Guid.NewGuid();

        var value = FieldValue.Restore(
            TestIds.FieldId,
            TestIds.CompanyId,
            FieldValueOwnerType.Product,
            TestIds.ProductId,
            TestIds.FormId,
            field.Id,
            "text",
            10,
            true,
            dateTime,
            guid,
            """{"name":"door"}""");

        Assert.Equal(TestIds.FieldId, value.Id);
        Assert.Equal(TestIds.CompanyId, value.CompanyId);
        Assert.Equal(FieldValueOwnerType.Product, value.OwnerType);
        Assert.Equal(TestIds.ProductId, value.OwnerId);
        Assert.Equal(TestIds.FormId, value.FormId);
        Assert.Equal(field.Id, value.FieldId);
        Assert.Equal("text", value.ValueString);
        Assert.Equal(10, value.ValueNumber);
        Assert.True(value.ValueBool);
        Assert.Equal(dateTime, value.ValueDateTime);
        Assert.Equal(guid, value.ValueGuid);
        Assert.Equal("""{"name":"door"}""", value.ValueJson);
    }

    [Fact]
    public void SetRawValues_WithStringValue_GetValueReturnsString()
    {
        var value = CreateFieldValue();

        value.SetRawValues("text", null, null, null, null, null);

        Assert.Equal("text", value.GetValue());
    }

    [Fact]
    public void SetValue_WithStringValue_GetValueReturnsString()
    {
        var value = CreateFieldValue();

        value.SetValue("text");

        Assert.Equal("text", value.GetValue());
    }

    [Fact]
    public void SetRawValues_WithNumberValue_GetValueReturnsNumber()
    {
        var value = CreateFieldValue();

        value.SetRawValues(null, 12.5, null, null, null, null);

        Assert.Equal(12.5, value.GetValue());
    }

    [Fact]
    public void SetRawValues_WithBoolValue_GetValueReturnsBool()
    {
        var value = CreateFieldValue();

        value.SetRawValues(null, null, true, null, null, null);

        Assert.Equal(true, value.GetValue());
    }

    [Fact]
    public void SetRawValues_WithDateTimeValue_GetValueReturnsDateTime()
    {
        var value = CreateFieldValue();
        var dateTime = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);

        value.SetRawValues(null, null, null, dateTime, null, null);

        Assert.Equal(dateTime, value.GetValue());
    }

    [Fact]
    public void SetRawValues_WithGuidValue_GetValueReturnsGuid()
    {
        var value = CreateFieldValue();
        var guid = Guid.NewGuid();

        value.SetRawValues(null, null, null, null, guid, null);

        Assert.Equal(guid, value.GetValue());
    }

    [Fact]
    public void SetRawValues_WithJsonValue_GetValueReturnsJsonElement()
    {
        var value = CreateFieldValue();

        value.SetRawValues(null, null, null, null, null, """{"name":"door"}""");

        var json = Assert.IsType<JsonElement>(value.GetValue());
        Assert.Equal("door", json.GetProperty("name").GetString());
    }

    [Fact]
    public void GetValue_WithoutRawValues_ReturnsNull()
    {
        var value = CreateFieldValue();

        Assert.Null(value.GetValue());
    }

    [Fact]
    public void CopyToProduct_CopiesFieldValueToAnotherProduct()
    {
        var source = CreateFieldValue();
        var dateTime = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var guid = Guid.NewGuid();
        source.SetRawValues("text", 12.5, true, dateTime, guid, """{"name":"door"}""");
        var targetProductId = Guid.NewGuid();

        var copy = source.CopyToProduct(targetProductId);

        Assert.NotEqual(source.Id, copy.Id);
        Assert.Equal(source.CompanyId, copy.CompanyId);
        Assert.Equal(FieldValueOwnerType.Product, copy.OwnerType);
        Assert.Equal(targetProductId, copy.OwnerId);
        Assert.Null(copy.FormId);
        Assert.Equal(source.FieldId, copy.FieldId);
        Assert.Equal(source.ValueString, copy.ValueString);
        Assert.Equal(source.ValueNumber, copy.ValueNumber);
        Assert.Equal(source.ValueBool, copy.ValueBool);
        Assert.Equal(source.ValueDateTime, copy.ValueDateTime);
        Assert.Equal(source.ValueGuid, copy.ValueGuid);
        Assert.Equal(source.ValueJson, copy.ValueJson);
    }

    private static FieldValue CreateFieldValue()
    {
        return DomainTestData.FieldValue();
    }

    private static FieldDefinition CreateFieldDefinition()
    {
        return DomainTestData.FieldDefinition(
            key: "width",
            name: "Width",
            isRequired: true,
            id: TestIds.FieldId);
    }
}
