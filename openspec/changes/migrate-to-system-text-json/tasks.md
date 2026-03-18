## 1. Project Setup

- [x] 1.1 Remove `<PackageReference Include="Newtonsoft.Json" .../>` from `SadConsole/SadConsole.csproj`

## 2. Custom Converters (SerializedTypes)

- [x] 2.1 Rewrite `SadConsole/SerializedTypes/Color.cs`: replace `Newtonsoft.Json.JsonConverter<Color>` with `System.Text.Json.Serialization.JsonConverter<Color>`; update `Read`/`Write` signatures to use `Utf8JsonReader`/`Utf8JsonWriter`
- [x] 2.2 Rewrite `SadConsole/SerializedTypes/Font.cs`: replace `Newtonsoft.Json.JsonConverter<IFont>` with STJ equivalent; update `Read`/`Write` to use `Utf8JsonReader`/`Utf8JsonWriter`
- [x] 2.3 Rewrite `SadConsole/SerializedTypes/Renderer.cs`: replace `Newtonsoft.Json.JsonConverter<IRenderer>` with STJ equivalent; update `Read`/`Write`
- [x] 2.4 Rewrite `SadConsole/SerializedTypes/ColoredGlyph.cs`: replace `Newtonsoft.Json.JsonConverter<ColoredGlyph>` with STJ equivalent; update `Read`/`Write`

## 3. Source-Generated JsonSerializerContext

- [x] 3.1 Create `SadConsole/Serialization/SadConsoleJsonContext.cs` as a `partial class SadConsoleJsonContext : JsonSerializerContext` with `[JsonSerializable]` for: `SadFont`, `ScreenObject`, `ScreenSurface`, `Console`, `AnimatedScreenObject`, `CellSurface`, `ColoredGlyph`, `ColoredGlyphSerialized`, `ColorSerialized`, `FontSerialized`, `ColoredString`, `ColoredGlyphState`, `Components.Cursor`, `Entities.Entity`, `Entities.AnimatedAppearanceComponent`, `UI.WindowConsole`, `SadRogue.Primitives.Color`, `SadRogue.Primitives.Point`, `SadRogue.Primitives.Rectangle`, `SadRogue.Primitives.Mirror`, `FocusBehavior`, and arrays/collections of the above
- [x] 3.2 Configure `JsonSerializerOptions` on the context: `WriteIndented = true`, `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull`, and register all four custom converters (Color, Font, Renderer, ColoredGlyph)

## 4. Core Serializer Rewrite

- [x] 4.1 Rewrite `SadConsole/Serializer.cs`: replace `JsonSerializerSettings _settings` with `JsonSerializerOptions _options`; replace `JsonConvert.SerializeObject` / `JsonConvert.DeserializeObject` calls with `JsonSerializer.Serialize` / `JsonSerializer.Deserialize` using the source-generated context
- [x] 4.2 Remove `Serializer.Contracts : DefaultContractResolver` inner class from `Serializer.cs`
- [x] 4.3 Remove `Serializer.LogTraceWriter : ITraceWriter` inner class from `Serializer.cs`
- [x] 4.4 Update `Serializer.Settings` public property: rename to `Options`, change type from `JsonSerializerSettings` to `JsonSerializerOptions`
- [x] 4.5 Update `Serializer.Save<T>` signature: change `JsonSerializerSettings? settings` parameter to `JsonSerializerOptions? options`
- [x] 4.6 Update `Serializer.Load<T>` signature: change `JsonSerializerSettings? settings` parameter to `JsonSerializerOptions? options`
- [x] 4.7 Update `Serializer.TryLoad<T>` signature: change `JsonSerializerSettings? settings` parameter to `JsonSerializerOptions? options`
- [x] 4.8 Remove `using Newtonsoft.Json` and related using directives from `Serializer.cs`

## 5. GameHost Font Loading

- [x] 5.1 Update `GameHost.LoadFont()` in `SadConsole/GameHost.cs`: remove `new Newtonsoft.Json.JsonSerializerSettings { TypeNameHandling.All }`, call `Serializer.Load<SadFont>` using STJ options; catch `System.Text.Json.JsonException` instead of `Newtonsoft.Json.JsonSerializationException`
- [x] 5.2 Update `LoadResourceFont()` local method in `GameHost.LoadDefaultFonts()`: replace `Newtonsoft.Json.JsonConvert.DeserializeObject<SadFont>(...)` with `JsonSerializer.Deserialize<SadFont>(json, SadConsoleJsonContext.Default.Options)`
- [x] 5.3 Remove `using Newtonsoft.Json` from `SadConsole/GameHost.cs`

## 6. SadFont Attribute

- [x] 6.1 In `SadConsole/SadFont.cs`, replace `[Newtonsoft.Json.JsonConstructor]` on the private parameterless constructor with `[System.Text.Json.Serialization.JsonConstructor]`

## 7. Polymorphic Interface Annotations

- [x] 7.1 Identify all concrete types that implement `IScreenObject` in the core library (ScreenObject, ScreenSurface, Console, AnimatedScreenObject, UI.WindowConsole, UI.ControlsConsole)
- [x] 7.2 Annotate `IScreenObject` (in `SadConsole/IScreenObject.cs` or wherever declared) with `[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]` and one `[JsonDerivedType(typeof(X), "X")]` per concrete type identified in 7.1
- [x] 7.3 Identify all concrete types that implement `Components.IComponent` in the core library (Components.Cursor, Entities.AnimatedAppearanceComponent; audit other components)
- [x] 7.4 Annotate `Components.IComponent` with `[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]` and one `[JsonDerivedType]` per concrete component type identified in 7.3
- [x] 7.5 Add `[JsonDerivedType]` entries for `IScreenObject` and `IComponent` to `SadConsoleJsonContext`

## 8. Domain Model Class Attribute Audit

- [x] 8.1 `SadConsole/ScreenObject.cs` and `ScreenObject.Serialization.cs`: remove `[JsonObject(MemberSerialization.OptIn)]`; add `[JsonIgnore]` to all public members that were previously excluded (not tagged `[DataMember]`); update `using` directives; ensure `[OnSerializing]`/`[OnSerialized]`/`[OnDeserialized]` hooks are preserved
- [x] 8.2 `SadConsole/ScreenSurface.cs`: remove `[JsonObject]`; replace `[JsonConverter(typeof(SerializedTypes.FontJsonConverter))]` and `[JsonConverter(typeof(SerializedTypes.RendererJsonConverter))]` with STJ equivalents; replace `[JsonConstructor]` with STJ version; add `[JsonIgnore]` to non-serialized public members
- [x] 8.3 `SadConsole/CellSurface.cs`: remove `[JsonObject]`; replace `[JsonConstructor]` with STJ version; add `[JsonIgnore]` to non-serialized public members
- [x] 8.4 `SadConsole/Console.cs`: remove `[JsonObject]`; add `[JsonIgnore]` to non-serialized public members
- [x] 8.5 `SadConsole/AnimatedScreenObject.cs` and `AnimatedScreenObject.IScreenSurface.cs`: remove `[JsonObject]`; replace `[JsonConverter]` attributes with STJ versions; replace `[JsonConstructor]` with STJ version; add `[JsonIgnore]` to non-serialized members
- [x] 8.6 `SadConsole/ColoredString.cs`: remove `[JsonObject]`; add `[JsonIgnore]` to non-serialized public members
- [x] 8.7 `SadConsole/ColoredGlyphState.cs`: replace `[JsonConstructor]` with STJ version
- [x] 8.8 `SadConsole/Components/Cursor.cs`: remove `[JsonObject]`; add `[JsonIgnore]` to non-serialized public members
- [x] 8.9 `SadConsole/UI/WindowConsole.cs`: remove `[JsonObject]`; add `[JsonIgnore]` to non-serialized public members
- [x] 8.10 `SadConsole/Entities/Entity.cs`: replace `[JsonConstructor]` with STJ version; add `[JsonIgnore]` to non-serialized public members
- [x] 8.11 `SadConsole/Entities/Entity.SingleCell.cs`: replace `[JsonConstructor]` with STJ version
- [x] 8.12 `SadConsole/Entities/AnimatedAppearanceComponent.cs`: remove `[JsonObject]`; add `[JsonIgnore]` to non-serialized public members
- [x] 8.13 Remove all remaining `using Newtonsoft.Json` directives from domain model files updated in 8.1–8.12

## 9. Playscii Reader Rewrite

- [x] 9.1 `SadConsole/Readers/Playscii.cs`: replace `[JsonProperty("char")]` on `Tile.glyph` with `[JsonPropertyName("char")]` from `System.Text.Json.Serialization`
- [x] 9.2 Rewrite `Playscii.ReadFromStream(StreamReader)`: replace `JsonTextReader` + `JObject` + `JToken.ReadFrom` with `JsonDocument.Parse(streamReader.BaseStream)` and `rootElement.Deserialize<Playscii>(SadConsoleJsonContext.Default.Options)`
- [x] 9.3 Remove `using Newtonsoft.Json` and `using Newtonsoft.Json.Linq` from `Readers/Playscii.cs`
- [x] 9.4 Add `[JsonSerializable(typeof(Playscii))]` to `SadConsoleJsonContext`

## 10. Build Verification

- [x] 10.1 Run `dotnet build SadConsole/SadConsole.csproj -f net8.0` and resolve all compiler errors
- [x] 10.2 Run `dotnet build SadConsole/SadConsole.csproj -f net9.0` and resolve all compiler errors
- [x] 10.3 Run `dotnet build SadConsole/SadConsole.csproj -f net10.0` and resolve all compiler errors
- [x] 10.4 Run `dotnet build SadConsole.Host.MonoGame/SadConsole.Host.MonoGame.csproj` and resolve all compiler errors
- [x] 10.5 Confirm no `IL2026`/`IL3050` (trim/AOT) warnings are emitted by the SadConsole assembly (run build with `/p:TreatWarningsAsErrors=false` and grep output for these codes)
