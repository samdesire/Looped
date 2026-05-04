using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LoopedAPI.Utilities;

public class UtcIsoConverter : JsonConverter<DateTime?>
{
    public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        var str = reader.GetString();
        if (string.IsNullOrEmpty(str))
            return null;

        if (!DateTime.TryParse(str, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            throw new JsonException("Invalid date/time format");

        // Convert to UTC based on Kind
        DateTime utcTime;
        if (parsed.Kind == DateTimeKind.Local)
        {
            utcTime = parsed.ToUniversalTime();
        }
        else if (parsed.Kind == DateTimeKind.Unspecified)
        {
            // Assume unspecified is local and convert to UTC
            utcTime = DateTime.SpecifyKind(parsed, DateTimeKind.Local).ToUniversalTime();
        }
        else // Already UTC
        {
            utcTime = parsed;
        }

        return utcTime;
    }

    public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
    {
        if (value == null)
            writer.WriteNullValue();
        else
            writer.WriteStringValue(value.Value.ToString("O")); // ISO 8601 UTC with Z
    }
}