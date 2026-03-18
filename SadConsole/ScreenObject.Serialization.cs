using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text.Json.Serialization;
using SadConsole.Components;
using SadRogue.Primitives;

namespace SadConsole;

/// <summary>
/// A generic object processed by SadConsole. Provides parent/child, components, and position.
/// </summary>
public partial class ScreenObject
{
    /// <summary>
    /// Serialization bridge for <see cref="Children"/>. System.Text.Json serializes and deserializes this property
    /// because <see cref="Children"/> is a read-only collection type.
    /// </summary>
    [JsonPropertyName("Children")]
    public IScreenObject[]? SerializedChildren
    {
        get => Children.ToArray();
        set
        {
            if (value == null) return;
            bool wasLocked = Children.IsLocked;
            Children.IsLocked = false;
            foreach (IScreenObject item in value)
                Children.Add(item);
            Children.IsLocked = wasLocked;
            UpdateAbsolutePosition();
        }
    }

    /// <summary>
    /// Serialization bridge for <see cref="ScreenObjectCollection.IsLocked"/> on <see cref="Children"/>.
    /// </summary>
    [JsonPropertyName("ChildrenLocked")]
    public bool SerializedChildrenLocked
    {
        get => Children.IsLocked;
        set => Children.IsLocked = value;
    }

    /// <summary>
    /// Serialization bridge for <see cref="SadComponents"/>. System.Text.Json serializes and deserializes this property
    /// because <see cref="SadComponents"/> is an <see cref="ObservableCollection{T}"/> whose setter is protected.
    /// </summary>
    [JsonPropertyName("Components")]
    public IComponent[]? SerializedComponents
    {
        get => SadComponents.ToArray();
        set
        {
            if (value == null) return;
            foreach (IComponent item in value)
                SadComponents.Add(item);
        }
    }
}
