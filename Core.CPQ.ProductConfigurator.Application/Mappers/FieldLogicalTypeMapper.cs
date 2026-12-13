using Core.CPQ.ProductConfigurator.Contract.Models.Enums;

namespace Core.CPQ.ProductConfigurator.Application.Mappers;

public static class FieldLogicalTypeMapper
{
    public static FieldLogicalType ToFieldLogicalType(this string type)
    {
        return Enum.TryParse<FieldLogicalType>(type, ignoreCase: true, out var fieldType)
               && Enum.IsDefined(fieldType)
            ? fieldType
            : throw new InvalidOperationException($"Unknown field type: {type}");
    }
}
