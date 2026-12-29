using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jetpack.Application.Converters;

public class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetDateTime();
        return DateOnly.FromDateTime(value);
    }

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
    {
        var iso = value.ToString("O");
        writer.WriteStringValue(iso);
    }
}
