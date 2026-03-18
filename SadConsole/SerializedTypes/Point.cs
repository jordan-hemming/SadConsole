#nullable disable
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using SadRogue.Primitives;

namespace SadConsole.SerializedTypes;

/// <summary>
/// Converts a <see cref="SadRogue.Primitives.Point"/> to/from JSON.
/// </summary>
/// <remarks>
/// <see cref="SadRogue.Primitives.Point"/> stores its data in public fields (<c>X</c> and <c>Y</c>),
/// which System.Text.Json does not serialize by default (only public properties are included).
/// This converter explicitly handles those fields.
/// </remarks>
public class PointJsonConverter : JsonConverter<Point>
{
    public override Point Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException("Expected start of object for Point.");

        int x = 0;
        int y = 0;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                return new Point(x, y);

            if (reader.TokenType != JsonTokenType.PropertyName)
                throw new JsonException("Expected property name.");

            string propertyName = reader.GetString()!;
            reader.Read();

            if (propertyName.Equals("X", StringComparison.OrdinalIgnoreCase))
                x = reader.GetInt32();
            else if (propertyName.Equals("Y", StringComparison.OrdinalIgnoreCase))
                y = reader.GetInt32();
            else
                reader.Skip();
        }

        throw new JsonException("Unexpected end of JSON for Point.");
    }

    public override void Write(Utf8JsonWriter writer, Point value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteNumber("X", value.X);
        writer.WriteNumber("Y", value.Y);
        writer.WriteEndObject();
    }
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
