#nullable disable
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using SadRogue.Primitives;
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace SadConsole.SerializedTypes;

public class ColorJsonConverter : JsonConverter<Color>
{
    public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var dto = JsonSerializer.Deserialize<ColorSerialized>(ref reader, options);
        return dto;
    }

    public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, (ColorSerialized)value, options);
    }
}

public struct ColorSerialized
{
    public byte R;
    public byte G;
    public byte B;
    public byte A;

    public static implicit operator ColorSerialized(Color color) =>
        new()
        {
            R = color.R,
            G = color.G,
            B = color.B,
            A = color.A,
        };

    public static implicit operator Color(ColorSerialized color) =>
        new(color.R, color.G, color.B, color.A);
}
