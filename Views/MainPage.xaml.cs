using CollectionManagement.Models;
using CollectionManagement.Services;

namespace CollectionManagement.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CollectionsList.ItemsSource = null;
            CollectionsList.ItemsSource = DataService.Collections;
        }

        private async void OnAddCollectionClicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(AddCollectionPage));
        }

        private async void OnCollectionSelected(object? sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is ItemCollection collection)
            {
                CollectionsList.SelectedItem = null;
                await Shell.Current.GoToAsync(nameof(CollectionViewPage), new Dictionary<string, object>
                {
                    ["Collection"] = collection
                });
            }
        }
    }
}
