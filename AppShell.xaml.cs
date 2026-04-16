namespace CollectionManagement
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.AddCollectionPage), typeof(Views.AddCollectionPage));
            Routing.RegisterRoute(nameof(Views.CollectionViewPage), typeof(Views.CollectionViewPage));
            Routing.RegisterRoute(nameof(Views.AddItemPage), typeof(Views.AddItemPage));
            Routing.RegisterRoute(nameof(Views.EditItemPage), typeof(Views.EditItemPage));
            Routing.RegisterRoute(nameof(Views.SummaryPage), typeof(Views.SummaryPage));
            Routing.RegisterRoute(nameof(Views.ImportAndExport), typeof(Views.ImportAndExport));
        }
    }
}
