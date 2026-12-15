using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.Serialization;

namespace Core.CPQ.Framework.Common.Helpers;

public static class EnumExtensions
{
    private static readonly ConcurrentDictionary<Enum, string> SharedEnumMemberValueCache = new();

    private static class EnumMemberValueCache<TEnum> where TEnum : struct, Enum
    {
        public static readonly ConcurrentDictionary<TEnum, string> Values = new();
    }

    /// <summary>
    /// Возвращает значение, указанное в [EnumMember(Value = "...")], или имя элемента перечисления.
    /// </summary>
    public static string GetEnumMemberValue(this Enum enumValue)
    {
        if (enumValue == null) throw new ArgumentNullException(nameof(enumValue));

        return SharedEnumMemberValueCache.GetOrAdd(enumValue, static value =>
        {
            var type = value.GetType();
            var memberName = value.ToString();
            var member = type.GetMember(memberName).FirstOrDefault();
            if (member != null)
            {
                var attr = member.GetCustomAttribute<EnumMemberAttribute>();
                if (attr?.Value != null)
                    return attr.Value;
            }
            return memberName;
        });
    }

    /// <summary>
    /// То же самое, но для nullable- и generic-версий: если значение null, возвращает null.
    /// </summary>
    public static string? GetEnumMemberValue<TEnum>(this TEnum? enumValue)
        where TEnum : struct, Enum
    {
        if (!enumValue.HasValue)
            return null;

        return EnumMemberValueCache<TEnum>.Values.GetOrAdd(enumValue.Value, static value =>
        {
            var memberName = value.ToString();
            var member = typeof(TEnum).GetMember(memberName).FirstOrDefault();
            if (member != null)
            {
                var attr = member.GetCustomAttribute<EnumMemberAttribute>();
                if (attr?.Value != null)
                    return attr.Value;
            }
            return memberName;
        });
    }
}
