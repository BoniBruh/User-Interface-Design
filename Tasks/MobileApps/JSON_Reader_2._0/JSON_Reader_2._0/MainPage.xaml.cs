using System;
using System.Net.Http;
using System.Threading.Tasks;
using AngleSharp.Html.Parser;
using Newtonsoft.Json;

namespace JSON_Reader_2._0
{
    /// <summary>
    /// JSON Reader 2.0 - .NET MAUI версия
    /// </summary>
    public partial class MainPage : ContentPage
    {
        // Reuse a single HttpClient instance
        private static readonly HttpClient _client = new HttpClient();

        public MainPage()
        {
            InitializeComponent();
        }

        // Button Event Handler
        private async void OnButtonClicked(object sender, EventArgs args)
        {
            try
            {
                // Download JSON
                var json = await _client.GetStringAsync(
                    new Uri("https://api.chucknorris.io/jokes/random"));

                // Deserialize the JSON
                var joke = JsonConvert.DeserializeObject<RootObject>(json);

                if (joke == null || string.IsNullOrWhiteSpace(joke.value))
                {
                    Joke.Text = "No joke received. Try again.";
                    return;
                }

                // Parse the HTML (some jokes съдържат HTML entities / тагове)
                var parser = new HtmlParser();
                var document = parser.ParseDocument(joke.value);
                var text = document.Body?.TextContent ?? joke.value;

                // Tell the Joke
                Joke.Text = text;
            }
            catch (Exception ex)
            {
                Joke.Text = "Error: " + ex.Message;
            }
        }
    }
}
