using CollectionManagement.Models;

namespace CollectionManagement.Views
{
    public partial class SummaryPage : ContentPage, IQueryAttributable
    {
        public SummaryPage()
        {
            InitializeComponent();
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Collection", out var collectionObj) && collectionObj is ItemCollection collection)
            {
                TitleLabel.Text = $"Podsumowanie kolekcji: {collection.Name}";

                int total = collection.Items.Count;
                int sold = collection.Items.Count(i => i.status == "Sprzedany");
                int forSale = collection.Items.Count(i => i.status == "Na sprzedaż");
                int toBuy = collection.Items.Count(i => i.status == "Chcę kupić");

                TotalLabel.Text = $"Wszystkie przedmioty: {total}";
                SoldLabel.Text = $"Sprzedane przedmioty: {sold}";
                ForSaleLabel.Text = $"Przedmioty na sprzedaż: {forSale}";
                ToBuyLabel.Text = $"Chcę kupić: {toBuy}";
            }
        }
    }
}