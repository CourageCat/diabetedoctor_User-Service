using System.Text.Json;
using System.Text.Json.Serialization;
using UserService.Domain.ValueObjects;

namespace UserService.Persistence.DependencyInjection.Extensions;

public class HealthRecordValueConverter : JsonConverter<HealthRecordValue>
{
    public override HealthRecordValue? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var type = doc.RootElement.GetProperty("Type").GetString();

        return type switch
        {
            "single" => JsonSerializer.Deserialize<SingleValue>(doc.RootElement.GetRawText(), options),
            "note" => JsonSerializer.Deserialize<NoteValue>(doc.RootElement.GetRawText(), options),
            "blood_pressure" => JsonSerializer.Deserialize<BloodPressureValue>(doc.RootElement.GetRawText(), options),
            _ => throw new JsonException($"Unknown type {type}")
        };
    }

    public override void Write(Utf8JsonWriter writer, HealthRecordValue value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case SingleValue s:
                JsonSerializer.Serialize(writer, s, options);
                break;
            case NoteValue n:
                JsonSerializer.Serialize(writer, n, options);
                break;
            case BloodPressureValue b:
                JsonSerializer.Serialize(writer, b, options);
                break;
            default:
                throw new JsonException($"Unknown subtype {value.GetType()}");
        }
    }
}
