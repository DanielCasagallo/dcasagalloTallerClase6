//using AndroidX.Navigation;
using Microsoft.Extensions.DependencyInjection;

namespace dcasagalloS6
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new Views.vEstudiante()));
        }
    }
}