using System.Diagnostics;
using CollectionManagement.Models;

namespace CollectionManagement.Services
{
    public static class DataService
    {
        public static List<ItemCollection> Collections { get; set; } = new List<ItemCollection>();

        public static string GetFilePath()
        {
            var path = Path.Combine(GetDataDirectoryPath(), "collections_index.txt");
            Debug.WriteLine($"[DATA PATH] {path}");
            Console.WriteLine($"[DATA PATH] {path}");
            return path;
        }

        private static string GetDataDirectoryPath() => Path.Combine(FileSystem.AppDataDirectory, "collections_data");
        private static string GetIndexFilePath() => Path.Combine(GetDataDirectoryPath(), "collections_index.txt");
        private static string GetCollectionFilePath(Guid collectionId) => Path.Combine(GetDataDirectoryPath(), $"{collectionId}.txt");

        private static string Escape(string value) => Uri.EscapeDataString(value ?? string.Empty);
        private static string Unescape(string value) => Uri.UnescapeDataString(value ?? string.Empty);

        public static void Save()
        {
            Directory.CreateDirectory(GetDataDirectoryPath());

            var indexLines = new List<string>();
            foreach (var col in Collections)
            {
                indexLines.Add($"{col.Id}|{Escape(col.Name)}|{Escape(col.CustomColumnName)}|{Escape(col.CustomColumnType)}|{Escape(col.CustomColumnOptions)}");

                var itemLines = new List<string>();
                foreach (var item in col.Items)
                {
                    itemLines.Add($"{Escape(item.name)}|{Escape(item.price)}|{Escape(item.status)}|{item.mark}|{Escape(item.CustomColumnValue)}");
                }

                File.WriteAllLines(GetCollectionFilePath(col.Id), itemLines);
            }

            File.WriteAllLines(GetIndexFilePath(), indexLines);
        }

        public static void Load()
        {
            Collections.Clear();
            var indexPath = GetIndexFilePath();

            if (!File.Exists(indexPath))
                return;

            var indexLines = File.ReadAllLines(indexPath);
            foreach (var indexLine in indexLines)
            {
                var parts = indexLine.Split('|');
                var collectionId = Guid.Parse(parts[0]);

                var collection = new ItemCollection
                {
                    Id = collectionId,
                    Name = Unescape(parts[1]),
                    CustomColumnName = Unescape(parts[2]),
                    CustomColumnType = Unescape(parts[3]),
                    CustomColumnOptions = Unescape(parts[4]),
                    Items = new List<Item>()
                };

                var collectionFilePath = GetCollectionFilePath(collectionId);
                var itemLines = File.ReadAllLines(collectionFilePath);

                foreach (var itemLine in itemLines)
                {
                    var itemParts = itemLine.Split('|');

                    var item = new Item
                    {
                        name = Unescape(itemParts[0]),
                        price = Unescape(itemParts[1]),
                        status = Unescape(itemParts[2]),
                        mark = int.Parse(itemParts[3]),
                        CustomColumnValue = Unescape(itemParts[4])
                    };

                    collection.Items.Add(item);
                }

                Collections.Add(collection);
            }
        }
    }
}
