## ADDED Requirements

### Requirement: Color is serialized as RGBA bytes
The `SadRogue.Primitives.Color` type SHALL be serialized as an object with four byte fields `R`, `G`, `B`, `A` via a custom `JsonConverter<Color>`. The converter SHALL be registered in the global `JsonSerializerOptions`.

#### Scenario: Color round-trips as RGBA object
- **WHEN** a `Color` value is serialized and then deserialized
- **THEN** the resulting color has the same R, G, B, and A component values

#### Scenario: Color JSON structure
- **WHEN** `Color.Red` (R=255, G=0, B=0, A=255) is serialized
- **THEN** the JSON is `{"R":255,"G":0,"B":0,"A":255}`

---

### Requirement: IFont is serialized as its name string
An `IFont` property SHALL be serialized as a plain JSON string containing the font's `Name`. On deserialization, the name SHALL be resolved against `GameHost.Instance.Fonts`; if not found, `GameHost.Instance.DefaultFont` SHALL be returned. The converter SHALL be registered in the global `JsonSerializerOptions`.

#### Scenario: Known font round-trips by name
- **WHEN** a font with name `"IBM_8x16"` is loaded and then a `ScreenSurface` using it is serialized and deserialized
- **THEN** the deserialized surface's `Font` is the same `IFont` instance (looked up by name)

#### Scenario: Unknown font falls back to default
- **WHEN** a JSON file references a font name that is not in `GameHost.Instance.Fonts`
- **THEN** the deserialized font property is `GameHost.Instance.DefaultFont`

---

### Requirement: IRenderer is serialized as its name string
An `IRenderer` property SHALL be serialized as a plain JSON string containing `IRenderer.Name`. On deserialization, the name SHALL be resolved via `GameHost.Instance.GetRenderer(name)`. The converter SHALL be registered in the global `JsonSerializerOptions`.

#### Scenario: Renderer round-trips by name
- **WHEN** a `ScreenSurface.Renderer` is serialized and deserialized
- **THEN** the deserialized renderer is the instance returned by `GameHost.Instance.GetRenderer` for that name

#### Scenario: Null renderer serializes as null
- **WHEN** a `ScreenSurface.Renderer` is `null` and the surface is serialized
- **THEN** the JSON property for `Renderer` is `null`

---

### Requirement: ColoredGlyph is serialized via DTO
A `ColoredGlyph` SHALL be serialized via the `ColoredGlyphSerialized` DTO (Foreground, Background, Glyph, Mirror, IsVisible, Decorators array). The converter SHALL be available for explicit use via `[JsonConverter(typeof(ColoredGlyphJsonConverter))]`.

#### Scenario: ColoredGlyph round-trips with all fields
- **WHEN** a `ColoredGlyph` with non-default foreground, background, glyph index, and mirror is serialized and deserialized
- **THEN** all fields are preserved
