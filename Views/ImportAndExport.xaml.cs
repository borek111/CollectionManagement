using CollectionManagement.Models;
using CollectionManagement.Services;
using CommunityToolkit.Maui.Storage;
using System.IO;

namespace CollectionManagement.Views;

public partial class ImportAndExport : ContentPage, IQueryAttributable
{
    private ItemCollection? _collection;

    public ImportAndExport()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Collection", out var collectionObj) && collectionObj is ItemCollection collection)
        {
            _collection = collection;
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    private async void OnExportClicked(object sender, EventArgs e)
    {
        if (_collection == null)
            return;

        try
        {
            var lines = _collection.Items
                .Select(item => $"name={item.name}|price={item.price}|status={item.status}|mark={item.mark}|custom={item.CustomColumnValue}")
                .ToArray();

            var tempPath = Path.Combine(FileSystem.CacheDirectory, $"{_collection.Name}.txt");
            File.WriteAllLines(tempPath, lines);

            await using var readStream = File.OpenRead(tempPath);
            var saveResult = await FileSaver.Default.SaveAsync($"{_collection.Name}.txt", readStream, CancellationToken.None);

            await DisplayAlert("Sukces", $"Zapisano do: {saveResult.FilePath}", "OK");
           
        }
        catch (Exception ex)
        {
            await DisplayAlert("Błąd", $"Błąd eksportu: {ex.Message}", "OK");
        }
    }

    private async void OnImportClicked(object sender, EventArgs e)
    {
        if (_collection == null)
        {
            await DisplayAlert("Błąd", "Nie udało się odczytać kolekcji.", "OK");
            return;
        }

        try
        {
            var fileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, new[] { ".txt" } },
                { DevicePlatform.Android, new[] { "text/plain" } },
                { DevicePlatform.iOS, new[] { "public.plain-text" } },
                { DevicePlatform.MacCatalyst, new[] { "public.plain-text" } }
            });

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Wybierz plik kolekcji .txt",
                FileTypes = fileTypes
            });

            if (result == null)
                return;

            if (!string.Equals(Path.GetExtension(result.FileName), ".txt", StringComparison.OrdinalIgnoreCase))
            {
                await DisplayAlert("Błąd", "Do importu wymagany jest plik .txt.", "OK");
                return;
            }

            var text = File.ReadAllText(result.FullPath);
            var lines = text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            int addedCount = 0;

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                var item = new Item();
                foreach (var part in parts)
                {
                    var kv = part.Split('=');
                    if (kv.Length == 2)
                    {
                        switch (kv[0])
                        {
                            case "name": item.name = kv[1]; break;
                            case "price": item.price = kv[1]; break;
                            case "status": item.status = kv[1]; break;
                            case "mark": if (int.TryParse(kv[1], out int m)) item.mark = m; break;
                            case "custom": item.CustomColumnValue = kv[1]; break;
                        }
                    }
                }

                if (!_collection.Items.Any(i => i.name == item.name && i.status == item.status))
                {
                    _collection.Items.Add(item);
                    addedCount++;
                }
            }

            DataService.Save();
            await DisplayAlert("Import", $"Pomyślnie dodano {addedCount} nowych przedmiotów ze wskazanego pliku.", "OK");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Błąd", "Nie udało się zaimportować: " + ex.Message, "OK");
        }
    }
}