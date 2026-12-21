using WorldExplorer.Models;

namespace WorldExplorer.Services;

public class UserDataService
{
    private const string SettingsFile = "settings.json";
    private const string FavouritesFile = "favourites.json";
    private const string ResultsFile = "quiz-results.json";

    public AppSettings Settings { get; private set; } = JsonStore.LoadOrDefault<AppSettings>(SettingsFile);
    public List<string> Favourites { get; private set; } = JsonStore.LoadOrDefault<List<string>>(FavouritesFile);
    public List<QuizResult> Results { get; private set; } = JsonStore.LoadOrDefault<List<QuizResult>>(ResultsFile);

    public bool IsFavourite(string name) => Favourites.Contains(name, StringComparer.OrdinalIgnoreCase);
    public void ToggleFavourite(string name)
    {
        var existing = Favourites.FirstOrDefault(x => string.Equals(x, name, StringComparison.OrdinalIgnoreCase));
        if (existing is null) Favourites.Add(name); else Favourites.Remove(existing);
        JsonStore.Save(FavouritesFile, Favourites);
    }

    public void UpdateSettings(Action<AppSettings> update)
    {
        update(Settings);
        JsonStore.Save(SettingsFile, Settings);
    }

    public void AddQuizResult(QuizResult result)
    {
        Results.Insert(0, result);
        JsonStore.Save(ResultsFile, Results);
    }
}
