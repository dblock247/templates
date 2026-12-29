using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jetpack.Application.Converters;

public class TimeOnlyJsonConverter : JsonConverter<TimeOnly>
{
    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return TimeOnly.Parse(value!);
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
    {
        var iso = value.ToString("O");
        writer.WriteStringValue(iso);
    }
}
