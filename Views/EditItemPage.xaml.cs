using CollectionManagement.Models;
using CollectionManagement.Services;
using Microsoft.Maui.Graphics;

namespace CollectionManagement.Views
{
    public partial class EditItemPage : ContentPage, IQueryAttributable
    {
        private ItemCollection? _collection;
        private Item? _item;
        private List<CustomFieldBinding> _customFields = new List<CustomFieldBinding>();
        private List<CustomColumnDefinition> _customColumnDefinitions = new List<CustomColumnDefinition>();

        private class CustomFieldBinding
        {
            public Entry? Entry { get; set; }
            public Picker? Picker { get; set; }
        }

        private class CustomColumnDefinition
        {
            public string Name { get; set; } = string.Empty;
            public string Type { get; set; } = "Tekst";
            public string OptionsRaw { get; set; } = string.Empty;
        }

        public EditItemPage()
        {
            InitializeComponent();
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Collection", out var collectionObj) && collectionObj is ItemCollection collection)
            {
                _collection = collection;
            }
            if (query.TryGetValue("Item", out var itemObj) && itemObj is Item item)
            {
                _item = item;
            }

            BuildCustomFields();
            FillForm();
        }

        private void BuildCustomFields()
        {
            CustomColumnsContainer.Children.Clear();
            _customFields.Clear();
            _customColumnDefinitions.Clear();

            if (_collection == null || _item == null)
                return;

            _customColumnDefinitions = ParseCustomColumnDefinitions(_collection);

            if (_customColumnDefinitions.Count > 0)
            {
                var values = SplitStoredValues(_item.CustomColumnValue);

                for (int i = 0; i < _customColumnDefinitions.Count; i++)
                {
                    var col = _customColumnDefinitions[i];
                    var label = new Label 
                    { 
                        Text = col.Name + ":", 
                        TextColor = Color.FromArgb("#2c3e50"), 
                        FontAttributes = FontAttributes.Bold 
                    };

                    CustomColumnsContainer.Children.Add(label);

                    if (col.Type == "Wybór")
                    { 
                        var picker = new Picker
                        {
                            BackgroundColor = Colors.White,
                            TextColor = Colors.Black,
                            Title = "Wybierz wartość",
                            TitleColor = Color.FromArgb("#7f8c8d")
                        };

                        var options = col.OptionsRaw
                            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(o => o.Trim())
                            .Where(o => !string.IsNullOrWhiteSpace(o))
                            .ToList();

                        foreach (var option in options)
                        {
                            picker.Items.Add(option);
                        }

                        if (i < values.Count)
                        {
                            var value = values[i].Trim();
                            var selectedIndex = picker.Items.IndexOf(value);
                            if (selectedIndex >= 0)
                            {
                                picker.SelectedIndex = selectedIndex;
                            }
                        }

                        CustomColumnsContainer.Children.Add(picker);
                        _customFields.Add(new CustomFieldBinding { Picker = picker });
                    }
                    else
                    {
                        var entry = new Entry
                        {
                            BackgroundColor = Colors.White,
                            TextColor = Colors.Black,
                            Keyboard = col.Type == "Liczba" ? Keyboard.Numeric : Keyboard.Default
                        };

                        if (i < values.Count) entry.Text = values[i];

                        CustomColumnsContainer.Children.Add(entry);
                        _customFields.Add(new CustomFieldBinding { Entry = entry });
                    }
                }
            }
        }

        private void FillForm()
        {
            if (_item == null)
                return;

            NameEntry.Text = _item.name;
            PriceEntry.Text = _item.price;
            StatusPicker.SelectedItem = _item.status;
            MarkEntry.Text = _item.mark.ToString();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var name = NameEntry.Text?.Trim() ?? "";

            if (string.IsNullOrEmpty(name))
            {
                await DisplayAlert("Błąd", "Nazwa jest wymagana", "OK");
                return;
            }

            if (_item == null)
            {
                await DisplayAlert("Błąd", "Nie udało się odczytać przedmiotu.", "OK");
                return;
            }

            _item.name = name;
            _item.price = PriceEntry.Text?.Trim() ?? "";
            _item.status = StatusPicker.SelectedItem?.ToString() ?? "Nowy";

            var customVals = new List<string>();
            for (int i = 0; i < _customFields.Count; i++)
            {
                var field = _customFields[i];
                var type = i < _customColumnDefinitions.Count ? _customColumnDefinitions[i].Type : "Tekst";
                var value = field.Entry != null
                    ? field.Entry.Text?.Trim() ?? string.Empty
                    : field.Picker?.SelectedItem?.ToString() ?? string.Empty;

                if (type == "Liczba" && !string.IsNullOrWhiteSpace(value) && !decimal.TryParse(value, out _))
                {
                    await DisplayAlert("Błąd", "Własna kolumna ma typ liczbowy - podaj poprawną liczbę.", "OK");
                    return;
                }

                customVals.Add(value);
            }
            _item.CustomColumnValue = string.Join(ItemCollection.MultiValueSeparator, customVals);

            if (int.TryParse(MarkEntry.Text, out int mark))
            {
                _item.mark = mark;
            }

            DataService.Save();
            await Shell.Current.GoToAsync("..");
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (_collection == null || _item == null)
                return;

            var confirm = await DisplayAlert("Potwierdzenie", "Czy na pewno chcesz usunąć ten przedmiot?", "Tak", "Nie");
            if (confirm)
            {
                _collection.Items.Remove(_item);
                DataService.Save();
                await Shell.Current.GoToAsync("..");
            }
        }

        private static List<string> SplitMulti(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new List<string>();

            return value.Split(new[] { ItemCollection.MultiValueSeparator }, StringSplitOptions.RemoveEmptyEntries)
                .Select(v => v.Trim())
                .ToList();
        }

        private static List<string> SplitStoredValues(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new List<string>();

            return value.Split(new[] { ItemCollection.MultiValueSeparator }, StringSplitOptions.None)
                .Select(v => v.Trim())
                .ToList();
        }

        private static List<CustomColumnDefinition> ParseCustomColumnDefinitions(ItemCollection collection)
        {
            var names = SplitMulti(collection.CustomColumnName);
            var types = SplitMulti(collection.CustomColumnType);
            var options = SplitOptionsByColumn(collection.CustomColumnOptions);

            var defs = new List<CustomColumnDefinition>();
            for (int i = 0; i < names.Count; i++)
            {
                var type = types.Count == 0 ? "Tekst" : (i < types.Count ? types[i] : types[^1]);
                var opt = options.Count == 0 ? string.Empty : (i < options.Count ? options[i] : options[^1]);

                defs.Add(new CustomColumnDefinition
                {
                    Name = names[i],
                    Type = string.IsNullOrWhiteSpace(type) ? "Tekst" : type,
                    OptionsRaw = opt
                });
            }

            return defs;
        }

        private static List<string> SplitOptionsByColumn(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new List<string>();

            return value.Split(new[] { ItemCollection.MultiValueSeparator }, StringSplitOptions.None)
                .Select(v => v.Trim())
                .ToList();
        }
    }
}