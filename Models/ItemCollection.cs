using System;
using System.Collections.Generic;

namespace CollectionManagement.Models
{
    public class ItemCollection
    {
        public const string MultiValueSeparator = "||";

        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string CustomColumnName { get; set; }
        public string CustomColumnType { get; set; } = "Tekst";
        public string CustomColumnOptions { get; set; } = "";
        public List<Item> Items { get; set; } = new List<Item>();
    }
}
