using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using SadConsole.Renderers;

namespace SadConsole.SerializedTypes;

/// <summary>
/// Converts a <see cref="IRenderer"/> to its <see cref="IRenderer.Name"/> value and back.
/// </summary>
public class RendererJsonConverter : JsonConverter<IRenderer>
{
    /// <inheritdoc/>
    public override IRenderer? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            reader.Read();
            return null;
        }

        string? name = reader.GetString();
        if (name is null)
            return null;

        return GameHost.Instance.GetRenderer(name);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, IRenderer? value, JsonSerializerOptions options)
    {
        if (value is null)
            writer.WriteNullValue();
        else
            writer.WriteStringValue(value.Name);
    }
}
