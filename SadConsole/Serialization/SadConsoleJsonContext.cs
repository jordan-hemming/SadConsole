using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using SadConsole.Components;
using SadConsole.Entities;
using SadConsole.SerializedTypes;
using SadRogue.Primitives;

namespace SadConsole.Serialization;

/// <summary>
/// Source-generated <see cref="JsonSerializerContext"/> covering all types used by SadConsole serialization.
/// </summary>
[JsonSourceGenerationOptions(
    WriteIndented = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(SadFont))]
[JsonSerializable(typeof(ScreenObject))]
[JsonSerializable(typeof(ScreenSurface))]
[JsonSerializable(typeof(SadConsole.Console))]
[JsonSerializable(typeof(AnimatedScreenObject))]
[JsonSerializable(typeof(CellSurface))]
[JsonSerializable(typeof(ColoredGlyph))]
[JsonSerializable(typeof(ColoredGlyph[]))]
[JsonSerializable(typeof(ColoredGlyphSerialized))]
[JsonSerializable(typeof(ColorSerialized))]
[JsonSerializable(typeof(FontSerialized))]
[JsonSerializable(typeof(ColoredString))]
[JsonSerializable(typeof(ColoredGlyphState))]
[JsonSerializable(typeof(Cursor))]
[JsonSerializable(typeof(Entity))]
[JsonSerializable(typeof(AnimatedAppearanceComponent))]
[JsonSerializable(typeof(UI.Window))]
[JsonSerializable(typeof(UI.ControlsConsole))]
[JsonSerializable(typeof(LayeredScreenSurface))]
[JsonSerializable(typeof(SurfaceComponentFollowTarget))]
[JsonSerializable(typeof(Timer))]
[JsonSerializable(typeof(EntityManager))]
[JsonSerializable(typeof(UI.ControlHost))]
[JsonSerializable(typeof(Color))]
[JsonSerializable(typeof(Point))]
[JsonSerializable(typeof(Rectangle))]
[JsonSerializable(typeof(Mirror))]
[JsonSerializable(typeof(FocusBehavior))]
[JsonSerializable(typeof(IScreenObject[]))]
[JsonSerializable(typeof(IComponent[]))]
[JsonSerializable(typeof(List<ICellSurface>))]
[JsonSerializable(typeof(Readers.Playscii))]
public partial class SadConsoleJsonContext : JsonSerializerContext
{
    /// <summary>
    /// Creates a <see cref="JsonSerializerOptions"/> instance pre-configured with all SadConsole converters
    /// and the source-generated <see cref="SadConsoleJsonContext"/> as the type info resolver.
    /// </summary>
    public static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        };
        options.Converters.Add(new ColorJsonConverter());
        options.Converters.Add(new PointJsonConverter());
        options.Converters.Add(new FontJsonConverter());
        options.Converters.Add(new RendererJsonConverter());
        options.Converters.Add(new ColoredGlyphJsonConverter());
        options.Converters.Add(new ICellSurfaceJsonConverter());
        options.Converters.Add(new CellSurfaceJsonConverter());
        options.TypeInfoResolverChain.Add(SadConsoleJsonContext.Default);
        return options;
    }
}
