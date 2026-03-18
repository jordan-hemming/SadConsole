#nullable disable
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SadConsole.SerializedTypes;

public class FontJsonConverter : JsonConverter<IFont>
{
    public override IFont Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var dto = JsonSerializer.Deserialize<FontSerialized>(ref reader, options);
        return FontSerialized.ToFont(dto);
    }

    public override void Write(Utf8JsonWriter writer, IFont value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, FontSerialized.FromFont(value), options);
    }
}

public class FontSerialized
{
    public string Name { get; set; }

    public static FontSerialized FromFont(IFont font) =>
        new() { Name = font.Name };

    public static IFont ToFont(FontSerialized font)
    {
        if (font == null)
            return null;

        return GameHost.Instance.Fonts.ContainsKey(font.Name) ? GameHost.Instance.Fonts[font.Name] : GameHost.Instance.DefaultFont;
    }
}
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
