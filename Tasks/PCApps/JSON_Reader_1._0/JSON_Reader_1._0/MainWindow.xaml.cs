using System;
using System.Net.Http;
using AngleSharp.Html.Parser;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Newtonsoft.Json;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace JSON_Reader_1._0
{
    /// <summary>
    /// JSON Reader 1.0 (WinUI 3 version)
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        // Reuse a single HttpClient instance
        private static readonly HttpClient _client = new HttpClient();

        public MainWindow()
        {
            this.InitializeComponent();
        }

        // "New joke" button
        private async void Button_Get_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Download JSON
                var json = await _client.GetStringAsync(
                    new Uri("https://api.chucknorris.io/jokes/random"));

                // Deserialize the JSON
                var joke = JsonConvert.DeserializeObject<RootObject>(json);

                // Parse the HTML in the value field (if any)
                var parser = new HtmlParser();
                var doc = parser.ParseDocument(joke?.value ?? string.Empty);
                var text = doc.Body?.TextContent ?? string.Empty;

                // Show the joke
                Joke.Text = text;
            }
            catch (Exception ex)
            {
                Joke.Text = "Error: " + ex.Message;
            }
        }

        // "Tell joke" button
        private async void Button_Tell_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Joke.Text))
                return;

            try
            {
                // Speech synthesizer
                using var synth = new SpeechSynthesizer();

                // Create audio stream from text
                var stream = await synth.SynthesizeTextToStreamAsync(Joke.Text);

                // Play with MediaPlayer (no visible UI needed)
                var player = new MediaPlayer
                {
                    Source = MediaSource.CreateFromStream(stream, stream.ContentType)
                };
                player.Play();
            }
            catch (Exception ex)
            {
                // Fallback: just show error in the textbox
                Joke.Text = "Speech error: " + ex.Message;
            }
        }
    }
}
