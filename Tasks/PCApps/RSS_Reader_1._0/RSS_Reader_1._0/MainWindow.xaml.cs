using System;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Web.Syndication;

namespace RSS_Reader_1._0
{
    /// <summary>
    /// Business Logic (BL): RSS Reader 1.0
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        // View Model
        private readonly ObservableCollection<Item> Items = new ObservableCollection<Item>();

        // Constructor
        public MainWindow()
        {
            this.InitializeComponent();
            RSS.ItemsSource = Items;
        }

        // Button Click Event Handler
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Download();
        }

        // Download Handler
        private async void Download()
        {
            try
            {
                Items.Clear();

                var uri = new Uri(URI.Text);
                var client = new SyndicationClient();
                var feed = await client.RetrieveFeedAsync(uri);

                if (feed != null)
                {
                    foreach (var node in feed.Items)
                    {
                        Items.Add(new Item
                        {
                            Title = node.Title?.Text,
                            Link = node.Id,
                            PublishedDate = node.PublishedDate.ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Проста индикация за грешка – може да я подобрим по-късно
                Items.Clear();
                Items.Add(new Item
                {
                    Title = "Error",
                    Link = "",
                    PublishedDate = ex.Message
                });
            }
        }
    }
}
