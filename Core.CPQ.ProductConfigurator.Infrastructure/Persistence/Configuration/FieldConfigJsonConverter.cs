using System.Text.Json;
using System.Text.Json.Serialization;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Configuration;

public sealed class FieldConfigJsonConverter : JsonConverter<FieldConfig>
{
    public override FieldConfig Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("logicalType", out var typeProp) &&
            !root.TryGetProperty("type", out typeProp))
        {
            throw new JsonException("Missing field config type");
        }

        var type = (FieldType)typeProp.GetInt32();
        var targetType = type switch
        {
            FieldType.Text => typeof(TextFieldConfig),
            FieldType.Number => typeof(NumberFieldConfig),
            FieldType.Select => typeof(SelectFieldConfig),
            FieldType.Date => typeof(DateTimeFieldConfig),
            FieldType.Switch => typeof(SwitchFieldConfig),
            FieldType.User => typeof(UserFieldConfig),
            _ => throw new NotSupportedException(type.ToString())
        };

        return (FieldConfig)JsonSerializer.Deserialize(root.GetRawText(), targetType, options)!;
    }

    public override void Write(
        Utf8JsonWriter writer,
        FieldConfig value,
        JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }
}
