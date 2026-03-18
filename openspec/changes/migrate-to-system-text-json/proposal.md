## Why

SadConsole currently depends on Newtonsoft.Json, which is not trim-compatible and blocks NativeAOT publishing. Replacing it with `System.Text.Json` (inbox in .NET 8+) removes this dependency and enables consumers to publish their SadConsole-based projects as NativeAOT binaries.

## What Changes

- **BREAKING** Remove `Newtonsoft.Json` NuGet dependency from `SadConsole.csproj`
- **BREAKING** `Serializer.Settings` changes type from `JsonSerializerSettings` to `JsonSerializerOptions`
- **BREAKING** `Serializer.Save<T>` / `Serializer.Load<T>` / `Serializer.TryLoad<T>` / `Serializer.Serialize<T>` / `Serializer.Deserialize<T>` signatures updated to accept `JsonSerializerOptions?` instead of `JsonSerializerSettings?`
- **BREAKING** `Serializer.Contracts` inner class removed; replaced by a source-generated `JsonSerializerContext`
- **BREAKING** `Serializer.LogTraceWriter` class removed (no STJ equivalent)
- **BREAKING** External `.font` files that use the Newtonsoft `$type` discriminator field will have it silently ignored on load (type is always `SadFont`; no polymorphism needed)
- Replace all `[Newtonsoft.Json.JsonObject]`, `[Newtonsoft.Json.JsonConstructor]`, and `[Newtonsoft.Json.JsonConverter]` attributes across domain model classes with their `System.Text.Json.Serialization` equivalents
- Replace all `JsonConverter<T>` implementations in `SerializedTypes/` with STJ equivalents (`Color`, `Font`, `Renderer`, `ColoredGlyph`)
- Rewrite `Readers/Playscii.cs` to use `System.Text.Json` (`JsonDocument` / `JsonElement`) instead of `Newtonsoft.Json.Linq` (`JToken`, `JObject`, `JsonTextReader`)
- Replace `[JsonProperty("char")]` in `Playscii.Tile` with `[JsonPropertyName("char")]`
- Add a source-generated `JsonSerializerContext` to make all serialization AOT-safe
- Add `[JsonPolymorphic]` / `[JsonDerivedType]` to `IScreenObject` and `Components.IComponent` hierarchies to replace `TypeNameHandling.All`
- `GameHost.LoadFont()` updated to catch `JsonException` instead of `JsonSerializationException`
- Legacy excluded files in `SerializedTypes/` (`AnimatedConsole.cs`, `Console.cs`, etc.) are left in place unchanged

## Capabilities

### New Capabilities

- `json-serialization`: Core serialization/deserialization API — the `Serializer` static class, its public options, and the source-generated context that makes it AOT-safe
- `json-polymorphism`: Polymorphic deserialization of `IScreenObject` children and `IComponent` SadComponents using STJ discriminators
- `json-converters`: Custom `JsonConverter<T>` implementations for `Color`, `IFont`, `IRenderer`, and `ColoredGlyph`
- `playscii-reader`: Import of Playscii `.psci` JSON files using `System.Text.Json`

### Modified Capabilities

<!-- No existing specs to delta against -->

## Impact

- **`SadConsole/SadConsole.csproj`**: Remove `Newtonsoft.Json` PackageReference
- **`SadConsole/Serializer.cs`**: Complete rewrite
- **`SadConsole/GameHost.cs`**: Font-loading methods updated
- **`SadConsole/SadFont.cs`**: `[Newtonsoft.Json.JsonConstructor]` → `[JsonConstructor]`
- **`SadConsole/SerializedTypes/Color.cs`**, **`Font.cs`**, **`Renderer.cs`**, **`ColoredGlyph.cs`**: Rewrite converters
- **`SadConsole/Readers/Playscii.cs`**: Rewrite DOM parsing
- **All domain classes** with `[JsonObject]` / `[JsonConstructor]` / `[JsonConverter]` attributes: Update attribute namespaces and adjust member visibility as needed for STJ opt-out default
- **New file**: `SadConsole/Serialization/SadConsoleJsonContext.cs` — source-generated context
- **`SadConsole.Host.MonoGame`**: No direct changes; inherits the updated core library
- **Consumer impact**: Any user who passed `JsonSerializerSettings` to `Serializer.Save/Load` or directly referenced `Serializer.Contracts` / `Serializer.LogTraceWriter` must update their code
