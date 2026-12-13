using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Core.CPQ.ProductConfigurator.Application.Helpers;

internal static class EventDataExtractor
{
    public static Dictionary<string, object?> Extract(
        object? eventData,
        out string jsonEventData)
    {
        if (eventData is null)
        {
            jsonEventData = "{}";
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        }

        var json = JsonSerializer.Serialize(eventData);
        using var document = JsonDocument.Parse(json);

        if (document.RootElement.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            jsonEventData = "{}";
            return new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        }

        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw new ValidationException("Данные события должны быть JSON-объектом");

        jsonEventData = document.RootElement.GetRawText();

        return document.RootElement
            .EnumerateObject()
            .ToDictionary(
                property => property.Name,
                property => (object?)property.Value.Clone().Normalize(),
                StringComparer.OrdinalIgnoreCase);
    }

    public static JsonElement ParseEventDataJson(string json)
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
        return document.RootElement.Clone();
    }

    public static JsonElement ToEventDataJsonElement(object value)
    {
        using var document = JsonDocument.Parse(JsonSerializer.Serialize(value));
        return document.RootElement.Clone();
    }
}
