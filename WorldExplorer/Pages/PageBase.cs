using WorldExplorer.Services;

namespace WorldExplorer.Pages;

public class PageBase : ContentPage
{
    protected readonly CountryService Countries;
    protected readonly UserDataService UserData;
    protected PageBase(CountryService countries, UserDataService userData)
    {
        Countries = countries;
        UserData = userData;
        BackgroundColor = Application.Current?.RequestedTheme == AppTheme.Dark ? Color.FromArgb("#151923") : Color.FromArgb("#F5F7FB");
    }

    protected Label Heading(string text) => new() { Text = text, FontSize = 26, FontAttributes = FontAttributes.Bold, TextColor = Application.Current?.RequestedTheme == AppTheme.Dark ? Colors.White : Color.FromArgb("#172033") };
    protected Label Body(string text) => new() { Text = text, FontSize = 14, TextColor = Application.Current?.RequestedTheme == AppTheme.Dark ? Color.FromArgb("#D5D9E2") : Color.FromArgb("#475569") };
    protected Button ActionButton(string text, Action action)
    {
        var button = new Button { Text = text, CornerRadius = 12, BackgroundColor = Color.FromArgb("#3157D5"), TextColor = Colors.White, Padding = new Thickness(14, 10) };
        button.Clicked += (_, _) => action();
        return button;
    }
    protected async Task EnsureDataAsync()
    {
        if (Countries.Countries.Count == 0)
        {
            var message = await Countries.LoadAsync();
            if (!string.IsNullOrWhiteSpace(message)) await DisplayAlertAsync("Country data", message, "OK");
        }
    }
}
