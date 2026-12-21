using WorldExplorer.Models;
using WorldExplorer.Services;
using Microsoft.Maui.Controls.Shapes;
namespace WorldExplorer.Pages;

//this page allows users to search, filter and sort countries - they can also select a country to see more info - a list is also displayed
public class CountriesPage : PageBase
{
    private readonly SearchBar _search = new() { Placeholder = "Search countries..." };
    private readonly Picker _region = new() { Title = "All regions" };
    private readonly Picker _sort = new() { Title = "Sort by" };
    private readonly CollectionView _list = new() { SelectionMode = SelectionMode.Single };
    private List<Country> _visible = new();

    public CountriesPage(CountryService countries, UserDataService userData) : base(countries, userData)
    {
        Title = "World Explorer";
        _region.ItemsSource = new[] { "All", "Africa", "Americas", "Asia", "Europe", "Oceania", "Antarctic" };
        _region.SelectedItem = UserData.Settings.DefaultRegion;
        _sort.ItemsSource = new[] { "Name", "Population", "Area" };
        _sort.SelectedItem = UserData.Settings.DefaultSort;
        _search.TextChanged += (_, _) => RefreshList();
        _region.SelectedIndexChanged += (_, _) => { UserData.UpdateSettings(s => s.DefaultRegion = _region.SelectedItem?.ToString() ?? "All"); RefreshList(); };
        _sort.SelectedIndexChanged += (_, _) => { UserData.UpdateSettings(s => s.DefaultSort = _sort.SelectedItem?.ToString() ?? "Name"); RefreshList(); };
        _list.ItemTemplate = new DataTemplate(() =>
        {
            var name = new Label { FontAttributes = FontAttributes.Bold, FontSize = 17, TextColor = Color.FromArgb("#172033") };
            name.SetBinding(Label.TextProperty, "Name.Common");
            var meta = new Label { FontSize = 12, TextColor = Color.FromArgb("#64748B") };
            meta.SetBinding(Label.TextProperty, new MultiBinding { StringFormat = "{0}  •  Population {1:N0}", Bindings = { new Binding("Region"), new Binding("Population") } });
            var fav = new Label { Text = "★", FontSize = 18, TextColor = Color.FromArgb("#E3A008"), VerticalOptions = LayoutOptions.Center };
            var row = new Grid { Padding = 12, ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto) }, BackgroundColor = Colors.White };
            row.Add(new VerticalStackLayout { Spacing = 3, Children = { name, meta } }); row.Add(fav, 1);
            return new Border { Stroke = Color.FromArgb("#E2E8F0"), StrokeThickness = 1, StrokeShape = new RoundRectangle { CornerRadius = 12 }, Margin = new Thickness(0, 4), Content = row };
        });
        _list.SelectionChanged += async (_, e) =>
        {
            if (e.CurrentSelection.FirstOrDefault() is Country selected)
            {
                _list.SelectedItem = null;
                await Navigation.PushAsync(new CountryDetailPage(Countries, UserData, selected));
            }
        };
        var controls = new Grid { ColumnDefinitions = { new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star) }, ColumnSpacing = 8 };
        controls.Add(_region); controls.Add(_sort, 1);
        Content = new VerticalStackLayout { Padding = 16, Spacing = 12, Children = { Heading("Explore the world"), Body("Search, filter and discover country information."), _search, controls, _list } };
        Loaded += async (_, _) => { await EnsureDataAsync(); RefreshList(); };
    }

    private void RefreshList()
    {
        IEnumerable<Country> query = Countries.Countries;
        var term = _search.Text?.Trim();
        if (!string.IsNullOrWhiteSpace(term)) query = query.Where(c => (c.Name?.Common ?? "").Contains(term, StringComparison.OrdinalIgnoreCase) || (c.Name?.Official ?? "").Contains(term, StringComparison.OrdinalIgnoreCase));
        var region = _region.SelectedItem?.ToString() ?? "All";
        if (region != "All") query = query.Where(c => string.Equals(c.Region, region, StringComparison.OrdinalIgnoreCase));
        query = (_sort.SelectedItem?.ToString() ?? "Name") switch { "Population" => query.OrderByDescending(c => c.Population), "Area" => query.OrderByDescending(c => c.Area), _ => query.OrderBy(c => c.Name?.Common) };
        _visible = query.ToList(); _list.ItemsSource = _visible;
    }
}
