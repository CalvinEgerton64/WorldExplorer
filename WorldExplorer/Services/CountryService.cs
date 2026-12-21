using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services;

public class CountryService
{
    private const string DataUrl = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    private static string CachePath => Path.Combine(FileSystem.AppDataDirectory, "countries-cache.json");
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(30) };

    public List<Country> Countries { get; private set; } = new();
    public DateTime? LastUpdated { get; private set; }

    // returns message when the app cannot load the data or had to used the cached data
    public async Task<string?> LoadAsync(bool refresh = false)
    {
        if (!refresh && TryLoadCache()) return null;
        try
        {
            var json = await _http.GetStringAsync(DataUrl);
            var loaded = JsonSerializer.Deserialize<List<Country>>(json, JsonOptions);
            if (loaded is not { Count: > 0 }) throw new JsonException("The country file was empty.");
            Countries = loaded.OrderBy(c => c.Name?.Common).ToList();
            await File.WriteAllTextAsync(CachePath, json);
            LastUpdated = DateTime.Now;
            return null;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or IOException)
        {
            if (TryLoadCache()) return "You're offline. Saved country data is being shown.";
            return "Country data could not be loaded. Check your internet connection and try again.";
        }
    }

    private bool TryLoadCache()
    {
        try
        {
            if (!File.Exists(CachePath)) return false;
            var loaded = JsonSerializer.Deserialize<List<Country>>(File.ReadAllText(CachePath), JsonOptions);
            if (loaded is not { Count: > 0 }) return false;
            Countries = loaded.OrderBy(c => c.Name?.Common).ToList();
            return true;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
