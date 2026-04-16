using CollectionManagement.Services;
using System.Diagnostics;

namespace CollectionManagement
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            Debug.WriteLine(DataService.GetFilePath());
            CollectionManagement.Services.DataService.Load();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}