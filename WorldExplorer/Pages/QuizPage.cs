using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Pages;

//shows geography questions using country info - checks user answers and keeps track of score - saves quiz results
public class QuizPage : PageBase
{
    private readonly Label _question = new() { FontSize = 20, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#172033") };
    private readonly VerticalStackLayout _answers = new() { Spacing = 8 };
    private readonly Label _progress = new() { FontSize = 13, TextColor = Color.FromArgb("#64748B") };
    private List<Country> _pool = new(); private int _index; private int _score; private int _total;
    public QuizPage(CountryService countries, UserDataService userData) : base(countries, userData)
    {
        Title = "Quiz";
        var start = ActionButton("Start geography quiz", StartQuiz);
        Content = new VerticalStackLayout { Padding = 18, Spacing = 14, Children = { Heading("Geography challenge"), Body("Choose the correct capital for each country."), start, _progress, _question, _answers } };
        Loaded += async (_, _) => await EnsureDataAsync();
    }
    private void StartQuiz()
    {
        _pool = Countries.Countries.Where(c => c.Capital is { Count: > 0 } && !string.IsNullOrWhiteSpace(c.Name?.Common)).OrderBy(_ => Random.Shared.Next()).Take(Math.Clamp(UserData.Settings.QuizQuestionCount, 5, 30)).ToList();
        _index = 0; _score = 0; _total = _pool.Count; ShowQuestion();
    }
    private void ShowQuestion()
    {
        _answers.Children.Clear();
        if (_index >= _total) { FinishQuiz(); return; }
        var country = _pool[_index]; _progress.Text = $"Question {_index + 1} of {_total}  •  Score: {_score}";
        _question.Text = $"What is the capital of {country.Name.Common}?";
        var options = new List<string> { country.CapitalDisplay };
        options.AddRange(Countries.Countries.Where(c => c.Name?.Common != country.Name.Common && c.Capital is { Count: > 0 }).OrderBy(_ => Random.Shared.Next()).Take(3).Select(c => c.CapitalDisplay));
        foreach (var option in options.OrderBy(_ => Random.Shared.Next()))
        {
            var button = new Button { Text = option, BackgroundColor = Colors.White, TextColor = Color.FromArgb("#172033"), CornerRadius = 10, BorderColor = Color.FromArgb("#CBD5E1"), BorderWidth = 1 };
            button.Clicked += async (_, _) => { var correct = option == country.CapitalDisplay; if (correct) _score++; await DisplayAlertAsync(correct ? "Correct" : "Not quite", correct ? "Well done!" : $"The answer is {country.CapitalDisplay}.", "Next"); _index++; ShowQuestion(); };
            _answers.Children.Add(button);
        }
    }
    private async void FinishQuiz()
    {
        var result = new QuizResult { Score = _score, Total = _total, PlayedAt = DateTime.Now };
        UserData.AddQuizResult(result); _progress.Text = $"Finished: {_score}/{_total} ({result.Percentage:0}%)"; _question.Text = "Quiz complete!";
        await DisplayAlertAsync("Quiz complete", $"You scored {_score} out of {_total} ({result.Percentage:0}%). Your result has been saved.", "OK");
    }
}
