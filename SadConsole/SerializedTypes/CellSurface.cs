using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using SadRogue.Primitives;

namespace SadConsole.SerializedTypes;

/// <summary>
/// JSON converter for <see cref="CellSurface"/> that explicitly serializes it as an object,
/// bypassing STJ's collection-type handling (CellSurface implements IEnumerable).
/// </summary>
public class CellSurfaceJsonConverter : JsonConverter<CellSurface>
{
    /// <inheritdoc/>
    public override CellSurface Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
            throw new JsonException($"Expected StartObject, got {reader.TokenType}");

        int width = 0, height = 0, viewWidth = 0, viewHeight = 0;
        int viewX = 0, viewY = 0;
        Color defaultFg = Color.White;
        Color defaultBg = Color.Transparent;
        int defaultGlyph = 0;
        int timesShiftedDown = 0, timesShiftedUp = 0, timesShiftedLeft = 0, timesShiftedRight = 0;
        bool usePrintProcessor = false;
        ColoredGlyphBase[]? cells = null;

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
                break;

            if (reader.TokenType != JsonTokenType.PropertyName)
                throw new JsonException("Expected PropertyName");

            string propertyName = reader.GetString()!;
            reader.Read();

            switch (propertyName)
            {
                case "$type":
                    // silently skip type discriminator
                    break;
                case "Width":
                    width = reader.GetInt32();
                    break;
                case "Height":
                    height = reader.GetInt32();
                    break;
                case "ViewWidth":
                    viewWidth = reader.GetInt32();
                    break;
                case "ViewHeight":
                    viewHeight = reader.GetInt32();
                    break;
                case "ViewX":
                    viewX = reader.GetInt32();
                    break;
                case "ViewY":
                    viewY = reader.GetInt32();
                    break;
                case "DefaultForeground":
                    defaultFg = JsonSerializer.Deserialize<Color>(ref reader, options);
                    break;
                case "DefaultBackground":
                    defaultBg = JsonSerializer.Deserialize<Color>(ref reader, options);
                    break;
                case "DefaultGlyph":
                    defaultGlyph = reader.GetInt32();
                    break;
                case "TimesShiftedDown":
                    timesShiftedDown = reader.GetInt32();
                    break;
                case "TimesShiftedUp":
                    timesShiftedUp = reader.GetInt32();
                    break;
                case "TimesShiftedLeft":
                    timesShiftedLeft = reader.GetInt32();
                    break;
                case "TimesShiftedRight":
                    timesShiftedRight = reader.GetInt32();
                    break;
                case "UsePrintProcessor":
                    usePrintProcessor = reader.GetBoolean();
                    break;
                case "Cells":
                    var glyphs = JsonSerializer.Deserialize<ColoredGlyph[]>(ref reader, options);
                    cells = glyphs;
                    break;
                default:
                    reader.Skip();
                    break;
            }
        }

        if (width <= 0 || height <= 0)
            throw new JsonException("CellSurface Width and Height must be > 0.");

        // If view dimensions not provided, default to full surface
        if (viewWidth <= 0) viewWidth = width;
        if (viewHeight <= 0) viewHeight = height;

        var surface = new CellSurface(viewWidth, viewHeight, width, height, cells)
        {
            DefaultForeground = defaultFg,
            DefaultBackground = defaultBg,
            DefaultGlyph = defaultGlyph,
            TimesShiftedDown = timesShiftedDown,
            TimesShiftedUp = timesShiftedUp,
            TimesShiftedLeft = timesShiftedLeft,
            TimesShiftedRight = timesShiftedRight,
            UsePrintProcessor = usePrintProcessor,
        };

        // Restore view position if it was scrolled
        if (viewX != 0 || viewY != 0)
            surface.ViewPosition = new Point(viewX, viewY);

        return surface;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, CellSurface value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        writer.WriteString("$type", "SadConsole.CellSurface");
        writer.WriteNumber("Width", value.Width);
        writer.WriteNumber("Height", value.Height);
        writer.WriteNumber("ViewWidth", value.ViewWidth);
        writer.WriteNumber("ViewHeight", value.ViewHeight);
        writer.WriteNumber("ViewX", value.ViewPosition.X);
        writer.WriteNumber("ViewY", value.ViewPosition.Y);
        writer.WriteNumber("DefaultGlyph", value.DefaultGlyph);
        writer.WriteNumber("TimesShiftedDown", value.TimesShiftedDown);
        writer.WriteNumber("TimesShiftedUp", value.TimesShiftedUp);
        writer.WriteNumber("TimesShiftedLeft", value.TimesShiftedLeft);
        writer.WriteNumber("TimesShiftedRight", value.TimesShiftedRight);
        writer.WriteBoolean("UsePrintProcessor", value.UsePrintProcessor);

        writer.WritePropertyName("DefaultForeground");
        JsonSerializer.Serialize(writer, value.DefaultForeground, options);

        writer.WritePropertyName("DefaultBackground");
        JsonSerializer.Serialize(writer, value.DefaultBackground, options);

        writer.WritePropertyName("Cells");
        writer.WriteStartArray();
        foreach (var cell in value.Cells)
            JsonSerializer.Serialize(writer, (ColoredGlyph)cell, options);
        writer.WriteEndArray();

        writer.WriteEndObject();
    }
}

/// <summary>
/// JSON converter for <see cref="ICellSurface"/> that dispatches to <see cref="CellSurfaceJsonConverter"/>.
/// This avoids STJ's built-in polymorphism on a collection type.
/// </summary>
public class ICellSurfaceJsonConverter : JsonConverter<ICellSurface>
{
    private static readonly CellSurfaceJsonConverter _inner = new();

    /// <inheritdoc/>
    public override ICellSurface Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        _inner.Read(ref reader, typeof(CellSurface), options);

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, ICellSurface value, JsonSerializerOptions options) =>
        _inner.Write(writer, (CellSurface)value, options);
}
