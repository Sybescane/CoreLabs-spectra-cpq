using System.Text.Json;

namespace Core.CPQ.ProductConfigurator.Application.Helpers;

internal static class ValueNormalizer
{
    public static object? Normalize(this object? value)
    {
        return value switch
        {
            JsonElement je => je.ValueKind switch
            {
                JsonValueKind.String => je.GetString(),
                JsonValueKind.Number => je.TryGetInt64(out var l) ? l : je.GetDouble(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => null,
                _ => JsonSerializer.Deserialize<object>(je.GetRawText())
            },
            _ => value
        };
    }
}
