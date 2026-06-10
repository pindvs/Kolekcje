using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Kolekcje.Models;
using Kolekcje.Views;

namespace Kolekcje
{
    public partial class MainPage : ContentPage
    {
        public List<Collection> CollectionList { get; set; } = new List<Collection>();
        private Collection selectedCollection;

        public MainPage()
        {
            InitializeComponent();

            Debug.WriteLine($"Dane programu: {FileSystem.AppDataDirectory}");
            CollectionList = CollectionStorage.LoadCollections();
            RefreshCollections();
        }

        private void RefreshCollections()
        {
            CollectionViewCollections.ItemsSource = null;
            CollectionViewCollections.ItemsSource = CollectionList;
        }

        private void CollectionViewCollections_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedCollection = e.CurrentSelection.FirstOrDefault() as Collection;
            RefreshCollections();
        }

        private void ButtonAddCollection_Clicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(EntryNewCollection.Text))
            {
                CollectionList.Add(new Collection { CollectionName = EntryNewCollection.Text.Trim() });
                EntryNewCollection.Text = string.Empty;
                CollectionStorage.SaveCollections(CollectionList);
                RefreshCollections();
            }
        }

        private async void ButtonEditCollection_Clicked(object sender, EventArgs e)
        {
            if (selectedCollection != null)
            {
                await Navigation.PushAsync(new EditPage(CollectionList, selectedCollection));
            }
        }

        private void ButtonDeleteCollection_Clicked(object sender, EventArgs e)
        {
            if (selectedCollection != null)
            {
                CollectionList.Remove(selectedCollection);
                CollectionStorage.SaveCollections(CollectionList);
                selectedCollection = null;
                RefreshCollections();
            }
        }
    }
}
