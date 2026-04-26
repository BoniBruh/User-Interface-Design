using System.Text.Json;

namespace WeatherMauiApp.Services
{
    public class WeatherService
    {
        private const string ApiKey = "11908ccb8beaed94d1097819116679a6";
        private const string BaseUrl = "https://api.openweathermap.org/data/2.5/weather";

        private static readonly HttpClient HttpClient = new();

        public async Task<Models.WeatherInfo?> GetWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return null;

            string url = $"{BaseUrl}?q={city}&appid={ApiKey}&units=metric&lang=bg";

            var response = await HttpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var temp = root.GetProperty("main").GetProperty("temp").GetDouble();
            var description = root.GetProperty("weather")[0].GetProperty("description").GetString() ?? "";
            var icon = root.GetProperty("weather")[0].GetProperty("icon").GetString() ?? "";
            var name = root.GetProperty("name").GetString() ?? city;

            return new Models.WeatherInfo
            {
                City = name,
                Temperature = temp,
                Description = description,
                Icon = icon
            };
        }
    }
}
