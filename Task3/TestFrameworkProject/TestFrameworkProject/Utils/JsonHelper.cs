using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskTwoTestProject.Utils;

public static class JsonHelper
{
    private static readonly Dictionary<string, object> _cache = new();

    public static T LoadFromFile<T>(string path)
    {
        if (_cache.TryGetValue(path, out var cached))
            return (T)cached;

        if (!File.Exists(path))
            throw new FileNotFoundException($"JSON file not found: {path}");

        var json = File.ReadAllText(path);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };
        
        var result = JsonSerializer.Deserialize<T>(json, options);

        if (result == null)
            throw new InvalidOperationException($"Failed to deserialize JSON file: {path}");

        _cache[path] = result;
        return result;
    }
}