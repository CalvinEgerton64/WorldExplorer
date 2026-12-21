using WorldExplorer.Services;
using Microsoft.Maui.Controls.Shapes;
namespace WorldExplorer.Pages;

//shows the previous quiz results - displays best score and average
public class StatisticsPage : PageBase
{
    private readonly VerticalStackLayout _content = new() { Spacing = 10 };
    public StatisticsPage(CountryService countries, UserDataService userData) : base(countries, userData)
    {
        Title = "Statistics";
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = 18, Spacing = 12, Children = { Heading("Your quiz statistics"), _content } } };
        Loaded += (_, _) => Refresh();
    }
    private void Refresh()
    {
        _content.Children.Clear(); var results = UserData.Results;
        _content.Children.Add(Body($"Quizzes completed: {results.Count}"));
        _content.Children.Add(Body($"Favourite countries: {UserData.Favourites.Count}"));
        if (results.Count == 0) { _content.Children.Add(Body("Complete a quiz to see your results here.")); return; }
        _content.Children.Add(Body($"Best score: {results.Max(r => r.Percentage):0}%"));
        _content.Children.Add(Body($"Average score: {results.Average(r => r.Percentage):0}%"));
        _content.Children.Add(new Label { Text = "Recent attempts", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#172033") });
        foreach (var r in results.Take(20)) _content.Children.Add(new Border { Padding = 10, Stroke = Color.FromArgb("#CBD5E1"), StrokeShape = new RoundRectangle { CornerRadius = 10 }, Content = Body($"{r.PlayedAt:g} — {r.Score}/{r.Total} ({r.Percentage:0}%)") });
    }
}
