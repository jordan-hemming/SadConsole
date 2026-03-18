## ADDED Requirements

### Requirement: IScreenObject hierarchy supports polymorphic serialization
The `IScreenObject` interface SHALL be annotated with `[JsonPolymorphic]` and `[JsonDerivedType]` for every known concrete subtype in the core library. The type discriminator property name SHALL be `"$type"` and the discriminator values SHALL be short human-readable strings.

#### Scenario: ScreenObject is written with discriminator
- **WHEN** a `ScreenObject` instance is serialized as `IScreenObject`
- **THEN** the JSON contains `"$type": "ScreenObject"`

#### Scenario: ScreenSurface is written with discriminator
- **WHEN** a `ScreenSurface` instance is serialized as `IScreenObject`
- **THEN** the JSON contains `"$type": "ScreenSurface"`

#### Scenario: Console is written with discriminator
- **WHEN** a `Console` instance is serialized as `IScreenObject`
- **THEN** the JSON contains `"$type": "Console"`

#### Scenario: AnimatedScreenObject is written with discriminator
- **WHEN** an `AnimatedScreenObject` instance is serialized as `IScreenObject`
- **THEN** the JSON contains `"$type": "AnimatedScreenObject"`

#### Scenario: Round-trip preserves concrete type
- **WHEN** a `ScreenSurface` is serialized as part of a `ScreenObject.Children` array and then deserialized
- **THEN** the deserialized element is an instance of `ScreenSurface` with all properties restored

#### Scenario: Unknown discriminator throws
- **WHEN** a JSON value with an unregistered `"$type"` is deserialized as `IScreenObject`
- **THEN** a `JsonException` is thrown

---

### Requirement: IComponent hierarchy supports polymorphic serialization
The `Components.IComponent` interface SHALL be annotated with `[JsonPolymorphic]` and `[JsonDerivedType]` for every known concrete component type in the core library.

#### Scenario: Cursor component round-trips via IComponent
- **WHEN** a `Components.Cursor` is serialized as `IComponent` and then deserialized
- **THEN** the deserialized value is a `Components.Cursor` with all properties restored

#### Scenario: AnimatedAppearanceComponent round-trips via IComponent
- **WHEN** an `Entities.AnimatedAppearanceComponent` is serialized as `IComponent` and then deserialized
- **THEN** the deserialized value is an `AnimatedAppearanceComponent` with all properties restored

---

### Requirement: Consumer types can be registered via TypeInfoResolverChain
Consumers who define custom `IScreenObject` subclasses or `IComponent` implementations SHALL be able to register those types for polymorphic deserialization by adding a custom `IJsonTypeInfoResolver` to `Serializer.Options.TypeInfoResolverChain` without modifying the core library.

#### Scenario: Custom subclass resolves via chained resolver
- **WHEN** a consumer adds a resolver for `MyCustomScreenObject` and serializes/deserializes it as `IScreenObject`
- **THEN** the deserialized value is an instance of `MyCustomScreenObject`
