## ADDED Requirements

### Requirement: Serializer uses System.Text.Json
The `Serializer` static class SHALL use `System.Text.Json.JsonSerializer` for all serialization and deserialization operations. It SHALL NOT reference `Newtonsoft.Json` in any form.

#### Scenario: Serialize to JSON string
- **WHEN** `Serializer.Serialize<T>(instance)` is called
- **THEN** it returns a JSON string produced by `System.Text.Json.JsonSerializer` using the configured `JsonSerializerOptions`

#### Scenario: Deserialize from JSON string
- **WHEN** `Serializer.Deserialize<T>(json)` is called
- **THEN** it returns an instance of `T` deserialized by `System.Text.Json.JsonSerializer` using the configured `JsonSerializerOptions`

#### Scenario: Save to file (uncompressed)
- **WHEN** `Serializer.Save<T>(instance, file, compress: false)` is called
- **THEN** a UTF-8 JSON file is written to disk using `System.Text.Json.JsonSerializer` with indented formatting

#### Scenario: Save to file (compressed)
- **WHEN** `Serializer.Save<T>(instance, file, compress: true)` is called
- **THEN** the JSON is written as UTF-32 bytes then compressed with GZip and written to the file

#### Scenario: Load from file (uncompressed)
- **WHEN** `Serializer.Load<T>(file, isCompressed: false)` is called
- **THEN** the file is read and deserialized into `T` using `System.Text.Json.JsonSerializer`

#### Scenario: Load from file (compressed)
- **WHEN** `Serializer.Load<T>(file, isCompressed: true)` is called
- **THEN** the file is GZip-decompressed and then deserialized into `T` using `System.Text.Json.JsonSerializer`

#### Scenario: TryLoad returns false on failure
- **WHEN** `Serializer.TryLoad<T>(file, ...)` is called and deserialization throws
- **THEN** the method returns `false` and `obj` is set to `default(T)`

---

### Requirement: Serializer exposes JsonSerializerOptions
The `Serializer` class SHALL expose a static `JsonSerializerOptions Options` property (replacing the former `JsonSerializerSettings Settings` property) that consumers can read or replace.

#### Scenario: Default options configured at startup
- **WHEN** the `Serializer` class is first accessed
- **THEN** `Options` is pre-configured with the SadConsole converters and the `SadConsoleJsonContext` as the type info resolver

#### Scenario: Consumer replaces options
- **WHEN** a consumer sets `Serializer.Options` to a custom `JsonSerializerOptions` instance
- **THEN** all subsequent `Serialize`/`Deserialize`/`Save`/`Load` calls use the new options

---

### Requirement: Source-generated JsonSerializerContext provides AOT safety
A `partial class SadConsoleJsonContext : JsonSerializerContext` SHALL be declared with `[JsonSerializable]` annotations covering all types that participate in serialization. All `JsonSerializer` calls in the library SHALL pass the context's options or use the context's typed overloads.

#### Scenario: Context covers all serializable types
- **WHEN** the project is compiled for NativeAOT
- **THEN** no IL2026/IL3050 warnings are emitted from the SadConsole assembly for serialization operations

#### Scenario: Typed serialize uses context
- **WHEN** `JsonSerializer.Serialize(instance, SadConsoleJsonContext.Default.ScreenObject)` is called
- **THEN** serialization completes without invoking runtime reflection
