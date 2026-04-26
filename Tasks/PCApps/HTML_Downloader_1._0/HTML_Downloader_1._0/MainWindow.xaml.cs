using System;
using System.Net.Http;
using System.Threading.Tasks;
using AngleSharp.Html.Parser;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace HTML_Downloader_1._0
{
    /// <summary>
    /// Business Logic (BL): HTML Downloader 1.0
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        // You can reuse a single HttpClient instance
        private readonly HttpClient _client = new HttpClient();

        // Constructor
        public MainWindow()
        {
            this.InitializeComponent();
        }

        // Button Click Event Handler
        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Download raw HTML
                string html = await Download(new Uri(URL.Text));

                // Parse HTML and extract text from <body>
                var parser = new HtmlParser();
                var document = parser.ParseDocument(html);
                string text = document.Body?.TextContent ?? string.Empty;

                HTML.Text = text;
            }
            catch (Exception ex)
            {
                HTML.Text = $"Error: {ex.Message}";
            }
        }

        // Download Handler
        private async Task<string> Download(Uri link)
        {
            return await _client.GetStringAsync(link);
        }
    }
}
