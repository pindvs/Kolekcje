using System.Collections.Generic;

namespace Kolekcje.Models
{
    public class Collection
    {
        public string CollectionName { get; set; } = "";
        public List<CollectionItem> Items { get; set; } = new List<CollectionItem>();
    }
}
