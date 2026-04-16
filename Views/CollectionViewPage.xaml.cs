using CollectionManagement.Models;
using CollectionManagement.Services;

namespace CollectionManagement.Views
{
    public partial class CollectionViewPage : ContentPage, IQueryAttributable
    {
        private ItemCollection? _collection;

        public CollectionViewPage()
        {
            InitializeComponent();
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Collection", out var collectionObj) && collectionObj is ItemCollection collection)
            {
                _collection = collection;
                Title = _collection.Name;
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (_collection == null)
                return;

            var sortedItems = _collection.Items
                .OrderBy(i => i.IsSold)
                .ToList();

            ItemsList.ItemsSource = null;
            ItemsList.ItemsSource = sortedItems;

            if (string.IsNullOrWhiteSpace(_collection.CustomColumnName))
            {
                CustomColHeader.Text = "Dane użytkownika";
            }
            else if (_collection.CustomColumnName.Contains(ItemCollection.MultiValueSeparator))
            {
                CustomColHeader.Text = string.Join(", ", _collection.CustomColumnName
                    .Split(new[] { ItemCollection.MultiValueSeparator }, StringSplitOptions.None)
                    .Select(v => v.Trim())
                    .Where(v => !string.IsNullOrWhiteSpace(v)));
            }
            else
            {
                CustomColHeader.Text = _collection.CustomColumnName;
            }
        }

        private async void OnDeleteCollectionClicked(object sender, EventArgs e)
        {
            if (_collection == null)
                return;

            var confirm = await DisplayAlert("Potwierdzenie", $"Czy na pewno chcesz bezpowrotnie usunąć kolekcję '{_collection.Name}' i wszystkie jej przedmioty?", "Tak, usuń", "Anuluj");
            if (confirm)
            {
                DataService.Collections.Remove(_collection);
                DataService.Save();
                await Shell.Current.GoToAsync("..");
            }
        }

        private async void OnAddItemClicked(object sender, EventArgs e)
        {
            if (_collection == null)
                return;

            await Shell.Current.GoToAsync(nameof(AddItemPage), new Dictionary<string, object>
            {
                ["Collection"] = _collection
            });
        }

        private async void OnSummaryClicked(object sender, EventArgs e)
        {
            if (_collection == null)
                return;

            await Shell.Current.GoToAsync(nameof(SummaryPage), new Dictionary<string, object>
            {
                ["Collection"] = _collection
            });
        }

        private async void OnImportExportClicked(object sender, EventArgs e)
        {
            if (_collection == null)
                return;

            await Shell.Current.GoToAsync(nameof(ImportAndExport), new Dictionary<string, object>
            {
                ["Collection"] = _collection
            });
        }

        private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
        {
            if (_collection != null && e.CurrentSelection.FirstOrDefault() is Item item)
            {
                ItemsList.SelectedItem = null;
                await Shell.Current.GoToAsync(nameof(EditItemPage), new Dictionary<string, object>
                {
                    ["Collection"] = _collection,
                    ["Item"] = item
                });
            }
        }
    }
}