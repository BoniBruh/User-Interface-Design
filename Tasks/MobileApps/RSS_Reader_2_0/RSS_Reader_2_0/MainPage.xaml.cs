using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace RSS_Reader_2_0
{
    public partial class MainPage : ContentPage
    {
        private static readonly HttpClient client = new HttpClient();

        public ObservableCollection<RssItem> Items { get; set; }
            = new ObservableCollection<RssItem>();

        public MainPage()
        {
            InitializeComponent();
            List.ItemsSource = Items;
        }

        private async void OnLoadClicked(object sender, EventArgs e)
        {
            try
            {
                Items.Clear();

                var url = UrlEntry.Text;

                if (string.IsNullOrWhiteSpace(url))
                {
                    await DisplayAlert("Error", "Please enter RSS URL.", "OK");
                    return;
                }

                var xml = await client.GetStringAsync(url);

                var doc = XDocument.Parse(xml);

                foreach (var item in doc.Descendants("item"))
                {
                    Items.Add(new RssItem
                    {
                        Title = item.Element("title")?.Value ?? "",
                        Description = item.Element("description")?.Value ?? "",
                        Date = item.Element("pubDate")?.Value ?? ""
                    });
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }
    }

    public class RssItem
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Date { get; set; }
    }
}
