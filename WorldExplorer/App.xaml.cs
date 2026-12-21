using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;
namespace WorldExplorer
{
    public partial class App : Application
    {
        public App(AppShell shell)
        {
            InitializeComponent();
            MainPage = shell;
        }
    }
}