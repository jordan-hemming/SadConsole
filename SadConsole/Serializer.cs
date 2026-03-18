using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using SadConsole.Serialization;

namespace SadConsole;

/// <summary>
/// Common serialization tasks for SadConsole.
/// </summary>
public static class Serializer
{
    private static JsonSerializerOptions _options;

    static Serializer()
    {
        _options = SadConsoleJsonContext.CreateOptions();
    }

    /// <summary>
    /// The options to use during <see cref="Save{T}(T, string, bool, JsonSerializerOptions)"/> and <see cref="Load{T}(string, bool, JsonSerializerOptions)"/>.
    /// </summary>
    public static JsonSerializerOptions Options
    {
        get => _options;
        set => _options = value;
    }

    /// <summary>
    /// A shortcut for serialization that uses <see cref="JsonSerializer.Serialize{T}(T, JsonSerializerOptions?)"/> with the <see cref="Options"/> property defined by this class.
    /// </summary>
    /// <typeparam name="T">The object type to serialize.</typeparam>
    /// <param name="instance">The object to serialize.</param>
    /// <returns>A json encoded string.</returns>
    public static string Serialize<T>(T instance) =>
        JsonSerializer.Serialize(instance, _options);

    /// <summary>
    /// A shortcut for deserialization that uses <see cref="JsonSerializer.Deserialize{T}(string, JsonSerializerOptions?)"/> with the <see cref="Options"/> property defined by this class.
    /// </summary>
    /// <param name="json">The json string to create an object from.</param>
    /// <returns>An object created from the <paramref name="json"/> parameter.</returns>
    public static T Deserialize<T>(string json) =>
        JsonSerializer.Deserialize<T>(json, _options)!;

    /// <summary>
    /// Serializes the <paramref name="instance"/> to the specified file.
    /// </summary>
    /// <typeparam name="T">Type of object to serialize</typeparam>
    /// <param name="instance">The object to serialize.</param>
    /// <param name="file">The file to save the object to.</param>
    /// <param name="compress">When true, uses GZIP compression on the json string saved to the <paramref name="file"/></param>
    /// <param name="options">Optional options to use during serialization. If <see langword="null"/>, uses the <see cref="Options"/> property.</param>
    public static void Save<T>(T instance, string file, bool compress, JsonSerializerOptions? options = null)
    {
        if (GameHost.Instance.FileExists(file))
            GameHost.Instance.FileDelete(file);

        using (System.IO.Stream stream = GameHost.Instance.OpenStream(file, System.IO.FileMode.OpenOrCreate, System.IO.FileAccess.Write))
        {
            if (compress)
            {
                using (var sw = new System.IO.Compression.GZipStream(stream, System.IO.Compression.CompressionMode.Compress))
                {
                    byte[] bytes = Encoding.UTF32.GetBytes(JsonSerializer.Serialize(instance, options ?? _options));
                    sw.Write(bytes, 0, bytes.Length);
                }
            }
            else
            {
                using (var sw = new System.IO.StreamWriter(stream))
                    sw.Write(JsonSerializer.Serialize(instance, options ?? _options));
            }
        }
    }

    /// <summary>
    /// Deserializes a new instance of <typeparamref name="T"/> from the specified file.
    /// </summary>
    /// <typeparam name="T">The type of object to deserialize.</typeparam>
    /// <param name="file">The file to load from.</param>
    /// <param name="isCompressed">When true, indicates that the json <paramref name="file"/> should be decompressed with GZIP compression.</param>
    /// <param name="options">Optional options to use during deserialization. If <see langword="null"/>, uses the <see cref="Options"/> property.</param>
    /// <returns>A new object instance.</returns>
    public static T Load<T>(string file, bool isCompressed, JsonSerializerOptions? options = null)
    {
        SadConsole.GameHost.SerializerPathHint = System.IO.Path.GetDirectoryName(file) ?? string.Empty;

        using (System.IO.Stream fileObject = GameHost.Instance.OpenStream(file))
        {
            if (isCompressed)
            {
                using (var sw = new System.IO.Compression.GZipStream(fileObject, System.IO.Compression.CompressionMode.Decompress))
                {
                    using (var sr = new System.IO.StreamReader(sw, Encoding.UTF32))
                    {
                        string value = sr.ReadToEnd();
                        return JsonSerializer.Deserialize<T>(value, options ?? _options)!;
                    }
                }
            }
            else
            {
                using (var sr = new System.IO.StreamReader(fileObject))
                {
                    return JsonSerializer.Deserialize<T>(sr.ReadToEnd(), options ?? _options)!;
                }
            }
        }
    }

    /// <summary>
    /// Tries to load the file, returning it as the specified type.
    /// </summary>
    /// <param name="file">The file to load from.</param>
    /// <param name="isCompressed">When true, indicates that the json <paramref name="file"/> should be decompressed with GZIP compression.</param>
    /// <param name="obj">The loaded object.</param>
    /// <param name="options">Optional options to use during deserialization. If <see langword="null"/>, uses the <see cref="Options"/> property.</param>
    /// <typeparam name="T">The type of object to deserialize.</typeparam>
    /// <returns><see langword="true"/> if the object was loaded successfully; otherwise <see langword="false"/>.</returns>
    public static bool TryLoad<T>(string file, bool isCompressed, [NotNullWhen(true)] out T? obj, JsonSerializerOptions? options = null)
    {
        try
        {
            obj = Load<T>(file, isCompressed, options);
            if (obj is not null)
                return true;
            else
                return false;
        }
        catch (Exception)
        {
            obj = default(T);
            return false;
        }
    }
}
