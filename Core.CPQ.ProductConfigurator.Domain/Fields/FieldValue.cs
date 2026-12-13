using System.Text.Json;
using Core.CPQ.Framework.Common;

namespace Core.CPQ.ProductConfigurator.Domain.Fields;

public class FieldValue : DomainEntity
{
    private FieldValue()
    {
    }

    private FieldValue(
        Guid id,
        Guid companyId,
        FieldValueOwnerType ownerType,
        Guid ownerId,
        Guid? formId,
        Guid fieldId)
        : base(id)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (ownerId == Guid.Empty)
            throw new ArgumentException("Owner id is empty", nameof(ownerId));

        if (fieldId == Guid.Empty)
            throw new ArgumentException("Field id is empty", nameof(fieldId));

        CompanyId = companyId;
        OwnerType = ownerType;
        OwnerId = ownerId;
        FormId = formId;
        FieldId = fieldId;
    }

    public Guid CompanyId { get; private set; }

    public FieldValueOwnerType OwnerType { get; private set; }

    public Guid OwnerId { get; private set; }

    public Guid? FormId { get; private set; }

    public Guid FieldId { get; private set; }

    public string? ValueString { get; private set; }

    public double? ValueNumber { get; private set; }

    public bool? ValueBool { get; private set; }

    public DateTime? ValueDateTime { get; private set; }

    public Guid? ValueGuid { get; private set; }

    public string? ValueJson { get; private set; }

    public static FieldValue Create(
        Guid companyId,
        FieldValueOwnerType ownerType,
        Guid ownerId,
        Guid fieldId,
        Guid? formId = null)
    {
        return new FieldValue(
            Guid.NewGuid(),
            companyId,
            ownerType,
            ownerId,
            formId,
            fieldId);
    }

    public static FieldValue CreateWithDefaultValue(
        Guid companyId,
        FieldValueOwnerType ownerType,
        Guid ownerId,
        FieldDefinition field,
        Guid? formId = null)
    {
        var value = Create(
            companyId,
            ownerType,
            ownerId,
            field.Id,
            formId);

        value.SetValue(field.Config.GetDefaultValue());

        return value;
    }

    public static FieldValue Restore(
        Guid id,
        Guid companyId,
        FieldValueOwnerType ownerType,
        Guid ownerId,
        Guid? formId,
        Guid fieldId,
        string? valueString,
        double? valueNumber,
        bool? valueBool,
        DateTime? valueDateTime,
        Guid? valueGuid,
        string? valueJson)
    {
        var value = new FieldValue(
            id,
            companyId,
            ownerType,
            ownerId,
            formId,
            fieldId);

        value.ValueString = valueString;
        value.ValueNumber = valueNumber;
        value.ValueBool = valueBool;
        value.ValueDateTime = valueDateTime;
        value.ValueGuid = valueGuid;
        value.ValueJson = valueJson;

        return value;
    }

    public FieldValue CopyToProduct(Guid productId)
    {
        return Restore(
            Guid.NewGuid(),
            CompanyId,
            FieldValueOwnerType.Product,
            productId,
            formId: null,
            FieldId,
            ValueString,
            ValueNumber,
            ValueBool,
            ValueDateTime,
            ValueGuid,
            ValueJson);
    }

    public void SetRawValues(
        string? valueString,
        double? valueNumber,
        bool? valueBool,
        DateTime? valueDateTime,
        Guid? valueGuid,
        string? valueJson)
    {
        ValueString = valueString;
        ValueNumber = valueNumber;
        ValueBool = valueBool;
        ValueDateTime = valueDateTime;
        ValueGuid = valueGuid;
        ValueJson = valueJson;
    }

    public void SetValue(object? value)
    {
        string? valueString = null;
        double? valueNumber = null;
        bool? valueBool = null;
        DateTime? valueDateTime = null;
        Guid? valueGuid = null;
        string? valueJson = null;

        switch (value)
        {
            case null:
                break;
            case string stringValue:
                valueString = stringValue;
                break;
            case int intValue:
                valueNumber = intValue;
                break;
            case long longValue:
                valueNumber = longValue;
                break;
            case double doubleValue:
                valueNumber = doubleValue;
                break;
            case bool boolValue:
                valueBool = boolValue;
                break;
            case DateTime dateTimeValue:
                valueDateTime = dateTimeValue;
                break;
            case Guid guidValue:
                valueGuid = guidValue;
                break;
            default:
                valueJson = JsonSerializer.Serialize(value);
                break;
        }

        SetRawValues(
            valueString,
            valueNumber,
            valueBool,
            valueDateTime,
            valueGuid,
            valueJson);
    }

    public object? GetValue()
    {
        if (ValueString != null) return ValueString;
        if (ValueNumber != null) return ValueNumber;
        if (ValueBool != null) return ValueBool;
        if (ValueDateTime != null) return ValueDateTime;
        if (ValueGuid != null) return ValueGuid;
        if (ValueJson != null) return JsonSerializer.Deserialize<object>(ValueJson);

        return null;
    }
}

public enum FieldValueOwnerType
{
    Order = 1,
    Product = 2,
    Event = 3
}
