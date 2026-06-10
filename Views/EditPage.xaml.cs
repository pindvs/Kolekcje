using System;
using System.Collections.Generic;
using Kolekcje.Models;

namespace Kolekcje.Views
{
    public partial class EditPage : ContentPage
    {
        private List<Collection> collectionList;
        private Collection collection;
        private CollectionItem selectedItem;

        public EditPage(List<Collection> collectionList, Collection collection)
        {
            InitializeComponent();

            this.collectionList = collectionList;
            this.collection = collection;
            LabelCollectionName.Text = collection.CollectionName;
            RefreshItems();
        }

        private void RefreshItems()
        {
            CollectionViewItems.ItemsSource = null;
            CollectionViewItems.ItemsSource = collection.Items;
        }

        private void CollectionViewItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedItem = e.CurrentSelection.FirstOrDefault() as CollectionItem;
        }

        private async void ButtonAddItem_Clicked(object sender, EventArgs e)
        {
            string name = await DisplayPromptAsync("Nazwa", " ");
            if (string.IsNullOrWhiteSpace(name)) return;
            string price = await DisplayPromptAsync("Cena", " ");
            string condition = await DisplayPromptAsync("Stan", "Nowy/używany:");

            var item = new CollectionItem
            {
                ItemValue = name.Trim(),
                Price = price?.Trim() ?? string.Empty,
                Condition = condition?.Trim() ?? string.Empty
            };

            collection.Items.Add(item);
            CollectionStorage.SaveCollections(collectionList);
            RefreshItems();
        }

        private async void ButtonUpdateItem_Clicked(object sender, EventArgs e)
        {
            if (selectedItem == null) return;

            string name = await DisplayPromptAsync("Nazwa", " ", initialValue: selectedItem.ItemValue);
            if (string.IsNullOrWhiteSpace(name)) return;
            string price = await DisplayPromptAsync("Cena", " ", initialValue: selectedItem.Price);
            string condition = await DisplayPromptAsync("Stan", "Nowy/używany:", initialValue: selectedItem.Condition);

            selectedItem.ItemValue = name.Trim();
            selectedItem.Price = price?.Trim();
            selectedItem.Condition = condition?.Trim();
            CollectionStorage.SaveCollections(collectionList);
            RefreshItems();
        }

        private void ButtonDeleteItem_Clicked(object sender, EventArgs e)
        {
            if (selectedItem != null)
            {
                collection.Items.Remove(selectedItem);
                CollectionStorage.SaveCollections(collectionList);
                selectedItem = null;
                RefreshItems();
            }
        }
    }
}
