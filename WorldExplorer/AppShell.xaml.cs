
using WorldExplorer.Pages;
using WorldExplorer.Services;

namespace WorldExplorer
{
    public partial class AppShell : Shell
    {
        // creates the pages and adds them to the app navigation
        public AppShell(CountryService countries, UserDataService userData)
        {
            FlyoutBehavior = FlyoutBehavior.Disabled;
            var tabs = new TabBar();
            tabs.Items.Add(new ShellContent { Title = "Countries", Route = "countries", ContentTemplate = new DataTemplate(() => new CountriesPage(countries, userData)) });
            tabs.Items.Add(new ShellContent { Title = "Compare", Route = "compare", ContentTemplate = new DataTemplate(() => new ComparePage(countries, userData)) });
            tabs.Items.Add(new ShellContent { Title = "Quiz", Route = "quiz", ContentTemplate = new DataTemplate(() => new QuizPage(countries, userData)) });
            tabs.Items.Add(new ShellContent { Title = "Stats", Route = "stats", ContentTemplate = new DataTemplate(() => new StatisticsPage(countries, userData)) });
            tabs.Items.Add(new ShellContent { Title = "Settings", Route = "settings", ContentTemplate = new DataTemplate(() => new SettingsPage(countries, userData)) });
            Items.Add(tabs);
        }
    }
}
