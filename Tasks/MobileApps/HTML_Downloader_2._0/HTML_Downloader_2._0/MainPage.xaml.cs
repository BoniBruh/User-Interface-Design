using System;
using System.Net.Http;
using System.Threading.Tasks;
using AngleSharp.Html.Parser;
using Microsoft.Maui.Controls;

namespace HTML_Downloader_2._0
{
    /// <summary>
    /// HTML Downloader 2.0 - .NET MAUI версия
    /// </summary>
    public partial class MainPage : ContentPage
    {
        // Reuse a single HttpClient
        private static readonly HttpClient _client = new HttpClient();

        public MainPage()
        {
            InitializeComponent();
        }

        // Button Click Event Handler
        private async void OnButtonClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(URL.Text) ||
                    !Uri.TryCreate(URL.Text, UriKind.Absolute, out var uri))
                {
                    await DisplayAlert("Error", "Please enter a valid URL.", "OK");
                    return;
                }

                // Get HTML
                string html = await Go(uri);

                // AngleSharp parsing – извличаме чист текст от <body>
                var parser = new HtmlParser();
                var document = parser.ParseDocument(html);
                string text = document.Body?.TextContent ?? string.Empty;

                // Show plain text
                HTML.Text = text;
            }
            catch (Exception ex)
            {
                HTML.Text = "Error: " + ex.Message;
            }
        }

        // Get the HTML
        private async Task<string> Go(Uri link)
        {
            return await _client.GetStringAsync(link);
        }
    }
}
