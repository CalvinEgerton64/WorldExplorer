using WorldExplorer.Models;
using WorldExplorer.Services;
using Microsoft.Maui.Controls.Shapes;
namespace WorldExplorer.Pages;

//this page shows more info about a selected country - shows details such as capital, population and languages - users can also add or remove a country from their favourites
public class CountryDetailPage : PageBase
{
    public CountryDetailPage(CountryService countries, UserDataService userData, Country country) : base(countries, userData)
    {
        Title = country.Name?.Common ?? "Country details";
        var favourite = new Button { Text = UserData.IsFavourite(Title) ? "★ Remove favourite" : "☆ Add favourite", BackgroundColor = Color.FromArgb("#3157D5"), TextColor = Colors.White, CornerRadius = 12 };
        favourite.Clicked += (_, _) => { UserData.ToggleFavourite(Title); favourite.Text = UserData.IsFavourite(Title) ? "★ Remove favourite" : "☆ Add favourite"; };
        var details = new VerticalStackLayout { Spacing = 10 };
        Add("Official name", country.Name?.Official);
        Add("Capital", country.CapitalDisplay);
        Add("Region", country.Region);
        Add("Subregion", country.Subregion);
        Add("Population", country.Population.ToString("N0"));
        Add("Area", country.Area.ToString("N2") + " km²");
        Add("Languages", country.LanguagesDisplay);
        Add("Currencies", country.CurrenciesDisplay);
        Add("Borders", country.Borders is { Count: > 0 } ? string.Join(", ", country.Borders) : "None listed");
        Add("Continents", country.Continents is { Count: > 0 } ? string.Join(", ", country.Continents) : "Not listed");
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 18, Spacing = 14, Children = { Heading(country.Name?.Common ?? "Unknown country"), favourite, new Border { Padding = 14, Stroke = Color.FromArgb("#E2E8F0"), StrokeShape = new RoundRectangle { CornerRadius = 14 }, Content = details } } } };
        void Add(string label, string? value) => details.Children.Add(new VerticalStackLayout { Spacing = 2, Children = { new Label { Text = label, FontSize = 12, TextColor = Color.FromArgb("#64748B") }, new Label { Text = string.IsNullOrWhiteSpace(value) ? "Not available" : value, FontSize = 16, TextColor = Color.FromArgb("#172033") } } });
    }
}
