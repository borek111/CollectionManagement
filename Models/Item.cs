using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionManagement.Models
{
    public class Item
    {
        public string name { get; set; }
        public string price { get; set; }
        public string status { get; set; }
        public int mark { get; set; }
        public string CustomColumnValue { get; set; }

        public bool IsSold => status?.ToLower() == "sprzedany";
        public Microsoft.Maui.Graphics.Color TextColor => IsSold ? Microsoft.Maui.Graphics.Colors.Gray : Microsoft.Maui.Graphics.Colors.Black;

        public Item(string name, string price, string status, int mark, string customColumnValue = "")
        {
                this.name = name;
                this.price = price;
                this.status = status;
                this.mark = mark;
                this.CustomColumnValue = customColumnValue;
        }

        public Item() { }

    }
}
