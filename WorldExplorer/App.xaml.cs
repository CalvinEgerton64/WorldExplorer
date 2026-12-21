using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Controls;
namespace WorldExplorer
{
    public partial class App : Application
    {
        // stores the main navigation page
        private readonly AppShell _shell;

        // starts the application and gets given the AppShell
        public App(AppShell shell)
        {
            InitializeComponent();
            _shell = shell;
        }

        // creates the main window when the app opens
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(_shell);
        }
    }
}