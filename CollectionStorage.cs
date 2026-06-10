using System.Collections.Generic;
using System.IO;
using Kolekcje.Models;

namespace Kolekcje
{
    public static class CollectionStorage
    {
        private static string FilePath => Path.Combine(FileSystem.AppDataDirectory, "collections.txt");
        public static List<Collection> LoadCollections()
        {
            List<Collection> collections = new List<Collection>();

            if (!File.Exists(FilePath))
            {
                return collections;
            }

            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(';');
                Collection collection = new Collection
                {
                    CollectionName = parts[0]
                };

                for (int i = 1; i < parts.Length; i++)
                {
                    string itemPart = parts[i];
                    if (string.IsNullOrWhiteSpace(itemPart)) continue;

                    string[] itemFields = itemPart.Split('~');
                    var item = new CollectionItem();
                    if (itemFields.Length >= 1) item.ItemValue = itemFields[0];
                    if (itemFields.Length >= 2) item.Price = itemFields[1];
                    if (itemFields.Length >= 3) item.Condition = itemFields[2];

                    collection.Items.Add(item);
                }

                collections.Add(collection);
            }

            return collections;
        }

        public static void SaveCollections(List<Collection> collections)
        {
            List<string> lines = new List<string>();

            foreach (Collection collection in collections)
            {
                List<string> parts = new List<string> { collection.CollectionName };

                foreach (CollectionItem item in collection.Items)
                {
                    parts.Add($"{item.ItemValue}~{item.Price}~{item.Condition}");
                }

                lines.Add(string.Join(";", parts));
            }

            File.WriteAllLines(FilePath, lines);
        }
    }
}
