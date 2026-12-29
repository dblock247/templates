using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bff.Backend.Converters;

public sealed class TimeOnlyJsonConverter : JsonConverter<TimeOnly>
{

    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return TimeOnly.Parse(value!);
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
    {
        var isoTime= value.ToString("O");
        writer.WriteStringValue(isoTime);
    }
}

