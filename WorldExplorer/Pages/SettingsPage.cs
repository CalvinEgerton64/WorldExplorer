using WorldExplorer.Services;

namespace WorldExplorer.Pages;

//lets users change the app settings - saves the settings so they are kept when app is reopened - lets users choose their own image
public class SettingsPage : PageBase
{
    private readonly Picker _theme = new() { Title = "Theme" };
    private readonly Picker _sort = new() { Title = "Default sort" };
    private readonly Picker _region = new() { Title = "Default region" };
    private readonly Picker _count = new() { Title = "Quiz questions" };
    private readonly Image _avatar = new() { HeightRequest = 100, WidthRequest = 100, Aspect = Aspect.AspectFill };
    public SettingsPage(CountryService countries, UserDataService userData) : base(countries, userData)
    {
        Title = "Settings";
        _theme.ItemsSource = new[] { "System", "Light", "Dark" }; _theme.SelectedItem = UserData.Settings.Theme;
        _sort.ItemsSource = new[] { "Name", "Population", "Area" }; _sort.SelectedItem = UserData.Settings.DefaultSort;
        _region.ItemsSource = new[] { "All", "Africa", "Americas", "Asia", "Europe", "Oceania", "Antarctic" }; _region.SelectedItem = UserData.Settings.DefaultRegion;
        _count.ItemsSource = new[] { "5", "10", "15", "20", "30" }; _count.SelectedItem = UserData.Settings.QuizQuestionCount.ToString();
        if (!string.IsNullOrWhiteSpace(UserData.Settings.AvatarPath) && File.Exists(UserData.Settings.AvatarPath)) _avatar.Source = ImageSource.FromFile(UserData.Settings.AvatarPath);
        _theme.SelectedIndexChanged += (_, _) => { var value = _theme.SelectedItem?.ToString() ?? "System"; UserData.UpdateSettings(s => s.Theme = value); ApplyTheme(value); };
        _sort.SelectedIndexChanged += (_, _) => UserData.UpdateSettings(s => s.DefaultSort = _sort.SelectedItem?.ToString() ?? "Name");
        _region.SelectedIndexChanged += (_, _) => UserData.UpdateSettings(s => s.DefaultRegion = _region.SelectedItem?.ToString() ?? "All");
        _count.SelectedIndexChanged += (_, _) => UserData.UpdateSettings(s => s.QuizQuestionCount = int.TryParse(_count.SelectedItem?.ToString(), out var n) ? n : 10);
        var photo = ActionButton("Choose profile image", ChooseAvatarAsync);
        var refresh = ActionButton("Refresh country data", RefreshDataAsync);
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 18, Spacing = 12, Children = { Heading("Settings"), Body("Your preferences are saved automatically on this device."), new Label { Text = "Appearance" }, _theme, new Label { Text = "Default country sort" }, _sort, new Label { Text = "Default region" }, _region, new Label { Text = "Quiz question count" }, _count, new Label { Text = "Profile image" }, _avatar, photo, refresh } } };
    }
    private void ApplyTheme(string theme)
    {
        if (Application.Current is null) return;
        Application.Current.UserAppTheme = theme switch { "Light" => AppTheme.Light, "Dark" => AppTheme.Dark, _ => AppTheme.Unspecified };
    }
    private async void ChooseAvatarAsync()
    {
        try
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Choose a profile image", FileTypes = FilePickerFileType.Images });
            if (file is null) return;
            var destination = Path.Combine(FileSystem.AppDataDirectory, "profile" + Path.GetExtension(file.FileName));
            await using var source = await file.OpenReadAsync(); await using var target = File.Create(destination); await source.CopyToAsync(target);
            UserData.UpdateSettings(s => s.AvatarPath = destination); _avatar.Source = ImageSource.FromFile(destination);
        }
        catch (Exception ex) { await DisplayAlertAsync("Image", $"Could not load the image: {ex.Message}", "OK"); }
    }
    private async void RefreshDataAsync()
    {
        var message = await Countries.LoadAsync(true);
        await DisplayAlertAsync("Country data", message ?? $"Updated {Countries.Countries.Count} countries.", "OK");
    }
}
