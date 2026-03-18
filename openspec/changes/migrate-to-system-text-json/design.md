## Context

SadConsole is a .NET graphics library that emulates text-mode console rendering via MonoGame or SFML. It uses Newtonsoft.Json extensively for serializing and deserializing the screen object hierarchy (save/load game state), font definitions, and the Playscii file format import.

Newtonsoft.Json relies on runtime reflection for contract resolution, type name handling, and converter dispatch — all of which are incompatible with .NET NativeAOT's requirement that all types be statically known at publish time. The `TypeNameHandling.All` feature (which embeds `"$type"` into every serialized object to enable polymorphic round-tripping) is especially problematic because it calls `Assembly.Load` + `Type.GetType` at runtime.

The project targets net8.0, net9.0, and net10.0 — all of which include `System.Text.Json` (STJ) inbox and have first-class NativeAOT/trim support via source generators.

## Goals / Non-Goals

**Goals:**
- Remove the `Newtonsoft.Json` NuGet dependency from `SadConsole.csproj`
- Achieve full trim- and NativeAOT-compatibility in the serialization layer
- Maintain the existing public API surface of `Serializer` as closely as possible (types adjusted for STJ)
- Preserve read-compatibility for the embedded `.font` resource files
- Preserve read-compatibility for external `.font` files shipped with the library (tolerate and ignore the `$type` field)
- Keep all excluded legacy files (`SerializedTypes/AnimatedConsole.cs`, etc.) unchanged

**Non-Goals:**
- Backward compatibility with saved game state files created by the old Newtonsoft-based serializer
- Migration of the Editor project (`SadConsole.Editor`)
- Supporting .NET versions below 8

## Decisions

### D1: Use STJ source-generated `JsonSerializerContext` for all serialization

**Decision:** All `JsonSerializer.Serialize` / `JsonSerializer.Deserialize` calls will be routed through a source-generated `partial class SadConsoleJsonContext : JsonSerializerContext`. This context is annotated with `[JsonSerializable(typeof(T))]` for every type that participates in serialization.

**Rationale:** Source generation is the only STJ path that is fully AOT-safe. Reflection-based STJ (`JsonSerializer.Serialize(obj)` without a context) still uses reflection and is not NativeAOT-compatible. The context also replaces the role of Newtonsoft's `DefaultContractResolver` — type mappings, converter selection, and naming policies are all configured through `JsonSerializerOptions` on the context.

**Alternative considered:** Reflection-based STJ (simpler, less code). Rejected because it does not achieve the NativeAOT goal.

---

### D2: Use `[JsonPolymorphic]` + `[JsonDerivedType]` for polymorphic hierarchies

**Decision:** The `IScreenObject` interface and `Components.IComponent` interface will be annotated with `[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]` and a `[JsonDerivedType]` entry for each known concrete subtype. The discriminator values will use a short string (e.g. `"ScreenObject"`, `"ScreenSurface"`) rather than the Newtonsoft `"Namespace.Class, Assembly"` format.

**Rationale:** STJ's built-in polymorphism support is statically declared — exactly what NativeAOT requires. The `$type` property name is preserved for readability and partial familiarity, though the value format changes.

**Alternative considered:** A custom `JsonConverter<IScreenObject>` that reads the `$type` field and dispatches manually. This would allow the old value format to be kept but is significantly more complex and fragile. Since save-file backward compat is not required, the clean approach is preferred.

**Extension point:** A future `IJsonTypeInfoResolver` can be registered on `JsonSerializerOptions` by consumers who subclass `ScreenObject` or implement custom `IComponent` types — STJ supports custom resolver chaining since .NET 8.

---

### D3: `SadFont` deserialization does not use polymorphism

**Decision:** `SadFont` (the only concrete `IFont` implementation) is deserialized directly as `SadFont`, never via `IFont`. The `$type` field present in external `.font` files is silently ignored (STJ ignores unknown properties by default when `JsonUnknownTypeHandling` is set, or the property is not mapped).

**Rationale:** `SadFont` is sealed and is the sole `IFont` implementation in the library. There is no need for type discrimination here. `LoadFont()` and `LoadResourceFont()` always produce a `SadFont`, so calling `JsonSerializer.Deserialize<SadFont>(json, context.Options)` is correct and sufficient.

---

### D4: `MemberSerialization.OptIn` → explicit `[JsonIgnore]` on excluded members

**Decision:** The Newtonsoft `[JsonObject(MemberSerialization.OptIn)]` pattern (only serialize members tagged `[DataMember]`) is replaced by STJ's opt-out default. Every public property/field that must NOT be serialized is given `[JsonIgnore]`. `[DataMember]` annotations are retained (STJ respects them for naming and ordering).

**Rationale:** STJ does not have an `OptIn` mode. The `[DataMember]` attribute is honoured by STJ for property naming (`Name = "..."`) and ordering but does not gate inclusion/exclusion. The audit of which members need `[JsonIgnore]` is done per class during the domain model update tasks.

**Alternative considered:** Annotating all desired members with `[JsonInclude]` and setting `JsonSerializerOptions.DefaultIgnoreCondition`. Rejected because `[JsonInclude]` only elevates non-public members; it does not suppress public ones. `[JsonIgnore]` is the correct tool.

---

### D5: Replace `Newtonsoft.Json.Linq` DOM with `System.Text.Json.JsonDocument`

**Decision:** `Readers/Playscii.cs` replaces `JsonTextReader` + `JToken.ReadFrom` + `JObject.ToObject` with `JsonDocument.Parse(stream)` + `rootElement.Deserialize<Playscii>(options)`. This is a near-direct API substitution.

**Rationale:** `JsonDocument` is the STJ DOM equivalent. `JsonElement.Deserialize<T>` (available since .NET 6) covers the `JObject.ToObject<T>()` use case exactly. `[JsonProperty("char")]` on `Playscii.Tile.glyph` becomes `[JsonPropertyName("char")]` from the STJ namespace.

---

### D6: Custom converters use STJ `JsonConverter<T>` API

**Decision:** The four active `SerializedTypes/` converters (`ColorJsonConverter`, `FontJsonConverter`, `RendererJsonConverter`, `ColoredGlyphJsonConverter`) are rewritten to implement `System.Text.Json.Serialization.JsonConverter<T>`, overriding `Read(ref Utf8JsonReader, Type, JsonSerializerOptions)` and `Write(Utf8JsonWriter, T, JsonSerializerOptions)`.

**Rationale:** The internal logic of each converter (DTO round-trips, name lookup, RGBA bytes) is unchanged — only the serializer API calls change. The converter instances are registered on the global `JsonSerializerOptions` (not via a contract resolver, which does not exist in STJ).

---

### D7: `Serializer.LogTraceWriter` is removed without replacement

**Decision:** `Serializer.LogTraceWriter : ITraceWriter` (a debug utility for capturing Newtonsoft's internal serialization trace) is removed. No STJ equivalent is provided.

**Rationale:** STJ does not expose an equivalent internal trace mechanism. The class was a developer debugging tool, not a public API used by consumers. If needed in future, STJ diagnostics can be accessed via `JsonSerializerOptions` debug settings or external logging.

---

## Risks / Trade-offs

| Risk | Mitigation |
|---|---|
| `[JsonPolymorphic]` requires exhaustive registration of all `IScreenObject` subtypes — third-party extensions will not be deserialized unless registered | Document the extension pattern: consumers implement a custom `IJsonTypeInfoResolver` and chain it via `JsonSerializerOptions.TypeInfoResolverChain`. Provide a helper API on `Serializer` if needed. |
| Moving from `OptIn` to opt-out serialization may accidentally expose internal state or cause infinite cycles via object graph references | Every affected class is audited during implementation; properties with back-references (e.g. `Parent`) already have `[IgnoreDataMember]` and will get `[JsonIgnore]` |
| STJ's `Utf8JsonWriter` / `Utf8JsonReader` API is lower-level than Newtonsoft's `JsonWriter` / `JsonReader` — the inactive `ScreenObject.cs` / `ScreenSurface.cs` converters (excluded from build) reference the Newtonsoft API | These files are not compiled and will be left in place; no migration needed |
| The `$type` discriminator value format changes (short name vs. assembly-qualified name) — any externally saved files that contain screen object hierarchies will not be loadable | Explicitly out of scope (no save-file backward compat required) |
| `SadConsoleJsonContext` must list every serializable type at compile time — additions or subclasses in host projects require updating the context or providing a supplemental context | Provide documentation; STJ's `TypeInfoResolverChain` allows host projects to extend without modifying the core context |

## Migration Plan

1. Update `SadConsole.csproj`: remove Newtonsoft.Json reference
2. Create `SadConsole/Serialization/SadConsoleJsonContext.cs` with the source-generated context skeleton
3. Rewrite the four active `SerializedTypes/` converters (Color, Font, Renderer, ColoredGlyph)
4. Rewrite `Serializer.cs` using STJ, wiring up the new context and converters
5. Update `GameHost.cs` font loading methods
6. Update `SadFont.cs` attribute
7. Audit and update all domain model classes (replace `[JsonObject]`/`[JsonConstructor]`/`[JsonConverter]`, add `[JsonIgnore]` where needed)
8. Add `[JsonPolymorphic]` / `[JsonDerivedType]` to `IScreenObject` and `IComponent`
9. Rewrite `Readers/Playscii.cs`
10. Verify build succeeds for all three target frameworks
11. Verify the embedded IBM fonts load correctly at runtime
