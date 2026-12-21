using WorldExplorer.Models;
using WorldExplorer.Services;
using Microsoft.Maui.Controls.Shapes;
namespace WorldExplorer.Pages;

//lets users to choose two countries and shows info for both countries side by side
public class ComparePage : PageBase
{
    private readonly Picker _first = new() { Title = "Choose first country" };
    private readonly Picker _second = new() { Title = "Choose second country" };
    private readonly VerticalStackLayout _results = new() { Spacing = 8 };
    public ComparePage(CountryService countries, UserDataService userData) : base(countries, userData)
    {
        Title = "Compare";
        var compare = ActionButton("Compare countries", ShowComparison);
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { Heading("Compare countries"), Body("Choose two countries to compare their key facts."), _first, _second, compare, _results } } };
        Loaded += async (_, _) => { await EnsureDataAsync(); var names = Countries.Countries.Select(c => c.Name?.Common ?? "").Where(n => n.Length > 0).OrderBy(n => n).ToList(); _first.ItemsSource = names; _second.ItemsSource = names; if (names.Count > 1) { _first.SelectedIndex = 0; _second.SelectedIndex = 1; } };
    }
    private void ShowComparison()
    {
        _results.Children.Clear();
        var a = Countries.Countries.FirstOrDefault(c => c.Name?.Common == _first.SelectedItem?.ToString());
        var b = Countries.Countries.FirstOrDefault(c => c.Name?.Common == _second.SelectedItem?.ToString());
        if (a is null || b is null || a == b) { _results.Children.Add(Body("Please choose two different countries.")); return; }
        AddRow("Capital", a.CapitalDisplay, b.CapitalDisplay); AddRow("Region", a.Region ?? "N/A", b.Region ?? "N/A");
        AddRow("Population", a.Population.ToString("N0"), b.Population.ToString("N0")); AddRow("Area (km²)", a.Area.ToString("N2"), b.Area.ToString("N2"));
        AddRow("Languages", a.LanguagesDisplay, b.LanguagesDisplay); AddRow("Currencies", a.CurrenciesDisplay, b.CurrenciesDisplay);
        void AddRow(string label, string left, string right) => _results.Children.Add(new Border { Padding = 10, Stroke = Color.FromArgb("#CBD5E1"), StrokeShape = new RoundRectangle { CornerRadius = 10 }, Content = new VerticalStackLayout { Children = { new Label { Text = label, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#3157D5") }, new Label { Text = $"{a.Name.Common}: {left}" }, new Label { Text = $"{b.Name.Common}: {right}" } } } });
    }
}
