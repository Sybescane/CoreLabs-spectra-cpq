using System.Text.Json;
using System.Text.Json.Serialization;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Application.Configurator.Converters;

public class FieldConfigConverter : JsonConverter<FieldConfig>
{
    public override FieldConfig Read(
        ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("type", out var tEl) &&
            !root.TryGetProperty("logicalType", out tEl))
        {
            throw new JsonException("Missing Type in FieldConfig");
        }

        var type = ReadFieldType(tEl);

        var target = type switch
        {
            FieldType.Text    => typeof(TextFieldConfig),
            FieldType.Number  => typeof(NumberFieldConfig),
            FieldType.Switch => typeof(SwitchFieldConfig),
            FieldType.Select    => typeof(SelectFieldConfig),
            // FieldType.Object  => typeof(ObjectFieldConfig),
            // FieldType.Array   => typeof(ArrayFieldConfig),
            FieldType.Date => typeof(DateTimeFieldConfig),
            FieldType.User => typeof(UserFieldConfig),
            _ => throw new NotSupportedException(type.ToString())
        };

        var raw = root.GetRawText();
        var cfg = (FieldConfig)JsonSerializer.Deserialize(raw, target, options)!;

        // switch (cfg)
        // {
        //     case ArrayFieldConfig arr:
        //     {
        //         var elRaw = root.GetProperty("ElementConfig").GetRawText();
        //         arr.ElementConfig = JsonSerializer.Deserialize<FieldConfig>(elRaw, options)!;
        //         break;
        //     }
        //     case ObjectFieldConfig obj when
        //         root.TryGetProperty("Fields", out var flds) &&
        //         flds.ValueKind == JsonValueKind.Array:
        //         obj.Fields = JsonSerializer.Deserialize<List<FieldDefinition>>(flds.GetRawText(), options)!;
        //         break;
        // }

        return cfg;
    }

    private static FieldType ReadFieldType(JsonElement typeElement)
    {
        return typeElement.ValueKind switch
        {
            JsonValueKind.Number => (FieldType)typeElement.GetInt32(),
            JsonValueKind.String when Enum.TryParse<FieldType>(typeElement.GetString(), true, out var type) => type,
            _ => throw new JsonException("Invalid Type in FieldConfig")
        };
    }

    public override void Write(
        Utf8JsonWriter writer, FieldConfig value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
