using System.Reflection;
using System.Runtime.Serialization;

namespace Core.CPQ.Framework.Common.Helpers;

public static class EnumExtensions
{
    /// <summary>
    /// Возвращает значение, указанное в [EnumMember(Value = "...")], или имя элемента перечисления.
    /// </summary>
    public static string GetEnumMemberValue(this Enum enumValue)
    {
        if (enumValue == null) throw new ArgumentNullException(nameof(enumValue));

        var type = enumValue.GetType();
        var memberName = enumValue.ToString();
        var member = type.GetMember(memberName).FirstOrDefault();
        if (member != null)
        {
            var attr = member.GetCustomAttribute<EnumMemberAttribute>();
            if (attr?.Value != null)
                return attr.Value;
        }
        return memberName;
    }

    /// <summary>
    /// То же самое, но для nullable- и generic-версий: если значение null, возвращает null.
    /// </summary>
    public static string? GetEnumMemberValue<TEnum>(this TEnum? enumValue)
        where TEnum : struct, Enum
    {
        return enumValue.HasValue
            ? ((Enum)(object)enumValue.Value).GetEnumMemberValue()
            : null;
    }
}
