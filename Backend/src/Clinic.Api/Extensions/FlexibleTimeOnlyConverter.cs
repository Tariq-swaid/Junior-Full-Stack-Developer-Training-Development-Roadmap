using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Clinic.Api.Extensions;

/// <summary>
/// Accepts "09:00" (what an HTML time input sends) and "09:00:00"; always writes "09:00:00".
/// The built-in converter only accepts the version with seconds.
/// </summary>
public sealed class FlexibleTimeOnlyConverter : JsonConverter<TimeOnly>
{
    private static readonly string[] Formats = { "HH:mm", "HH:mm:ss" };

    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.GetString();
        if (text is not null && TimeOnly.TryParseExact(text, Formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
            return value;

        throw new JsonException("Time must look like 09:00 or 09:00:00.");
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
}