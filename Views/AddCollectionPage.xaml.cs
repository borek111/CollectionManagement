using CollectionManagement.Models;
using CollectionManagement.Services;
using Microsoft.Maui.Graphics;

namespace CollectionManagement.Views
{
    public partial class AddCollectionPage : ContentPage
    {
        private readonly List<OptionalColumnRow> _optionalColumns = new();

        private class OptionalColumnRow
        {
            public Label NameLabel { get; set; }
            public Entry NameEntry { get; set; }
            public Label TypeLabel { get; set; }
            public Picker TypePicker { get; set; }
            public Entry OptionsEntry { get; set; }
            public Label OptionsLabel { get; set; }
        }

        public AddCollectionPage()
        {
            InitializeComponent();
            AddOptionalColumnRow();
        }

        private void OnAddOptionalColumnClicked(object sender, EventArgs e)
        {
            AddOptionalColumnRow();
        }

        private async void OnRemoveOptionalColumnClicked(object sender, EventArgs e)
        {
            if (_optionalColumns.Count == 0)
            {
                await DisplayAlert("Informacja", "Nie ma już kolumn opcjonalnych do usunięcia.", "OK");
                return;
            }

            var last = _optionalColumns[^1];
            OptionalColumnsContainer.Children.Remove(last.NameLabel);
            OptionalColumnsContainer.Children.Remove(last.NameEntry);
            OptionalColumnsContainer.Children.Remove(last.TypeLabel);
            OptionalColumnsContainer.Children.Remove(last.TypePicker);
            OptionalColumnsContainer.Children.Remove(last.OptionsLabel);
            OptionalColumnsContainer.Children.Remove(last.OptionsEntry);
            _optionalColumns.RemoveAt(_optionalColumns.Count - 1);
        }

        private void AddOptionalColumnRow()
        {
            var row = new OptionalColumnRow();

            row.NameLabel = new Label
            {
                Text = "Nazwa kolumny (opcjonalna):",
                TextColor = Color.FromArgb("#333333"),
                FontAttributes = FontAttributes.Bold,
                FontSize = 15
            };

            row.NameEntry = new Entry
            {
                Placeholder = "np. Wydawnictwo / Stan pudełka / Rok",
                PlaceholderColor = Color.FromArgb("#7f8c8d"),
                BackgroundColor = Colors.White,
                TextColor = Colors.Black
            };

            row.TypeLabel = new Label
            {
                Text = "Typ danych:",
                TextColor = Color.FromArgb("#333333"),
                FontAttributes = FontAttributes.Bold,
                FontSize = 15
            };

            row.TypePicker = new Picker
            {
                BackgroundColor = Colors.White,
                TextColor = Colors.Black
            };
            row.TypePicker.Items.Add("Tekst");
            row.TypePicker.Items.Add("Liczba");
            row.TypePicker.Items.Add("Wybór");
            row.TypePicker.SelectedIndex = 0;

            row.OptionsLabel = new Label
            {
                Text = "Opcje do wyboru (oddzielone przecinkiem):",
                TextColor = Color.FromArgb("#333333"),
                FontAttributes = FontAttributes.Bold,
                FontSize = 15,
                IsVisible = false
            };

            row.OptionsEntry = new Entry
            {
                Placeholder = "np. Nowy, Używany, Kolekcjonerski",
                PlaceholderColor = Color.FromArgb("#7f8c8d"),
                BackgroundColor = Colors.White,
                TextColor = Colors.Black,
                IsVisible = false
            };

            row.TypePicker.SelectedIndexChanged += (s, e) =>
            {
                var isChoice = row.TypePicker.SelectedItem?.ToString() == "Wybór";
                row.OptionsLabel.IsVisible = isChoice;
                row.OptionsEntry.IsVisible = isChoice;
                if (!isChoice)
                {
                    row.OptionsEntry.Text = string.Empty;
                }
            };

            OptionalColumnsContainer.Children.Add(row.NameLabel);
            OptionalColumnsContainer.Children.Add(row.NameEntry);
            OptionalColumnsContainer.Children.Add(row.TypeLabel);
            OptionalColumnsContainer.Children.Add(row.TypePicker);
            OptionalColumnsContainer.Children.Add(row.OptionsLabel);
            OptionalColumnsContainer.Children.Add(row.OptionsEntry);

            _optionalColumns.Add(row);
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var name = NameEntry.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                await DisplayAlert("Błąd", "Nazwa kolekcji nie może być pusta", "OK");
                return;
            }

            var customNames = new List<string>();
            var customTypes = new List<string>();
            var customOptions = new List<string>();

            foreach (var row in _optionalColumns)
            {
                var customCol = row.NameEntry.Text?.Trim() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(customCol))
                    continue;

                var customType = row.TypePicker.SelectedItem?.ToString() ?? "Tekst";
                var options = row.OptionsEntry.Text?.Trim() ?? string.Empty;

                if (customType == "Wybór" && string.IsNullOrWhiteSpace(options))
                {
                    await DisplayAlert("Błąd", $"Dla kolumny '{customCol}' typu 'Wybór' podaj możliwe opcje oddzielone przecinkiem.", "OK");
                    return;
                }

                customNames.Add(customCol);
                customTypes.Add(customType);
                customOptions.Add(options);
            }

            var customNamesValue = string.Join(ItemCollection.MultiValueSeparator, customNames);
            var customTypesValue = customTypes.Count > 0 ? string.Join(ItemCollection.MultiValueSeparator, customTypes) : "Tekst";
            var customOptionsValue = string.Join(ItemCollection.MultiValueSeparator, customOptions);

            var newCol = new ItemCollection
            {
                Name = name,
                CustomColumnName = customNamesValue,
                CustomColumnType = customTypesValue,
                CustomColumnOptions = customOptionsValue
            };
            DataService.Collections.Add(newCol);
            DataService.Save();

            await Shell.Current.GoToAsync("..");
        }
    }
}