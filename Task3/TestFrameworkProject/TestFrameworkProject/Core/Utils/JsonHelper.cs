using System.Text.Json;
using System.Text.Json.Serialization;

namespace TaskTwoTestProject.Utils;

public static class JsonHelper
{
    private static JsonSerializerOptions _options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
    
    public static T LoadFromFile<T>(string path)
    {
        Logger.Debug($"[JSON] Loading data from file: {path}");
        
        if (!File.Exists(path))
        {
            Logger.Error($"JSON file not found: {path}");
            throw new FileNotFoundException($"JSON file not found: {path}");
        }

        var json = File.ReadAllText(path);

        var result = JsonSerializer.Deserialize<T>(json, _options);

        if (result == null)
        {
            Logger.Error($"Failed to deserialize JSON file: {path}");
            throw new InvalidOperationException($"Failed to deserialize JSON file: {path}");
        }
        
        return result;
    }
}