namespace WeatherMauiApp.Models
{
    public class WeatherInfo
    {
        public string City { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;

        public string? IconUrl =>
            string.IsNullOrWhiteSpace(Icon)
                ? null
                : $"https://openweathermap.org/img/wn/{Icon}@4x.png";
    }
}
