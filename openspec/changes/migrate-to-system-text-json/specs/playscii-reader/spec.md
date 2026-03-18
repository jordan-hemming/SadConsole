## ADDED Requirements

### Requirement: Playscii reader uses System.Text.Json
The `Readers.Playscii` class SHALL read `.psci` JSON files using `System.Text.Json`. It SHALL NOT reference `Newtonsoft.Json`. The `Tile.glyph` field's JSON name remapping from `"char"` SHALL use `[JsonPropertyName("char")]`.

#### Scenario: Playscii file is parsed correctly
- **WHEN** `Playscii.ToScreenSurface(fileName, font)` is called with a valid `.psci` file
- **THEN** a `ScreenSurface` is returned with the correct dimensions and glyph/color data

#### Scenario: Playscii file from ZIP archive is parsed correctly
- **WHEN** `Playscii.ToScreenSurface(fileName, font, zipArchiveName: archivePath)` is called with a valid zip archive
- **THEN** a `ScreenSurface` is returned with the correct dimensions and glyph/color data

#### Scenario: Tile char property maps to glyph field
- **WHEN** a Playscii JSON tile contains `"char": 65`
- **THEN** the deserialized `Tile.glyph` value is `65`

#### Scenario: Missing Playscii file throws FileNotFoundException
- **WHEN** `Playscii.ToScreenSurface` is called with a path to a non-existent file
- **THEN** a `FileNotFoundException` is thrown

### Requirement: SadFont loads from embedded resource without $type
The embedded `IBM.font` and `IBM_ext.font` resources SHALL be deserializable by `GameHost.LoadDefaultFonts()` using `System.Text.Json` even though they do not contain a `$type` field.

#### Scenario: Embedded fonts load at startup
- **WHEN** a SadConsole game host initializes and calls `LoadDefaultFonts(null)`
- **THEN** `GameHost.EmbeddedFont` and `GameHost.EmbeddedFontExtended` are non-null `SadFont` instances with correct names and glyph dimensions

### Requirement: External font files tolerate $type field
External `.font` files that contain a `"$type"` field (as written by the old Newtonsoft-based `LoadFont()`) SHALL be loadable. The `$type` field SHALL be silently ignored during deserialization.

#### Scenario: Font file with $type field loads correctly
- **WHEN** `GameHost.LoadFont(path)` is called on a `.font` file that contains `"$type": "SadConsole.SadFont, SadConsole"`
- **THEN** a valid `SadFont` is returned with the correct name and glyph properties
