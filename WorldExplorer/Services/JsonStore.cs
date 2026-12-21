using System.Text.Json;

namespace WorldExplorer.Services;

public static class JsonStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private static string PathFor(string fileName) => Path.Combine(FileSystem.AppDataDirectory, fileName);

    public static T LoadOrDefault<T>(string fileName) where T : new()
    {
        try
        {
            var path = PathFor(fileName);
            if (!File.Exists(path)) return new T();
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options) ?? new T();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new T();
        }
    }

    public static void Save<T>(string fileName, T value)
    {
        var path = PathFor(fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(value, Options));
    }
}
