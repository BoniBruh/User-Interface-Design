using System.Diagnostics;
using System.Text.Json;

namespace WeatherMauiApp.Services
{
    public class CityImageService
    {
        private const string ApiKey = "53294296-29a2408578c8be46b034b28ad";
        private const string BaseUrl = "https://pixabay.com/api/";

        private readonly HttpClient _httpClient = new();

        public async Task<string?> GetCityPhotoUrlAsync(string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                return null;


            string encodedQuery = Uri.EscapeDataString(cityName.Trim());

            string url =
                $"{BaseUrl}?key={ApiKey}&q={encodedQuery}&image_type=photo&orientation=horizontal&safesearch=true&order=popular&per_page=10";

            Debug.WriteLine("[CityImageService] Request URL: " + url);

            try
            {
                var json = await _httpClient.GetStringAsync(url);
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("hits", out var hits))
                    return null;

                if (hits.GetArrayLength() == 0)
                    return null;


                var first = hits[0];

                if (first.TryGetProperty("largeImageURL", out var largeProp))
                    return largeProp.GetString();

                if (first.TryGetProperty("webformatURL", out var webProp))
                    return webProp.GetString();

                return null;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[CityImageService] Error: " + ex.Message);
                return null;
            }
        }
    }
}
