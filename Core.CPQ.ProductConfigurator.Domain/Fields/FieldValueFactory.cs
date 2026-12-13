namespace Core.CPQ.ProductConfigurator.Domain.Fields;

public static class FieldValueFactory
{
    public static IReadOnlyCollection<FieldValue> CreateDefaultValues(
        IFieldValueOwner owner,
        IEnumerable<FieldDefinition> fields,
        Guid? formId = null)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(fields);

        return fields
            .Select(field => CreateDefaultValue(owner, field, formId))
            .ToList();
    }

    public static FieldValue CreateDefaultValue(
        IFieldValueOwner owner,
        FieldDefinition field,
        Guid? formId = null)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(field);

        return FieldValue.CreateWithDefaultValue(
            owner.CompanyId,
            owner.FieldValueOwnerType,
            owner.Id,
            field,
            formId);
    }

}
