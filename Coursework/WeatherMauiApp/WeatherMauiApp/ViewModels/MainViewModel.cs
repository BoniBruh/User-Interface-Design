using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WeatherMauiApp.Models;
using WeatherMauiApp.Services;

namespace WeatherMauiApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly WeatherService _weatherService = new();
        private readonly CityImageService _cityImageService = new();

        private string _city = string.Empty;
        private WeatherInfo? _weather;
        private bool _isBusy;
        private string _errorMessage = string.Empty;
        private bool _hasWeather;
        private string _cityBackgroundUrl = string.Empty;

        public string City
        {
            get => _city;
            set { _city = value; OnPropertyChanged(); }
        }

        public WeatherInfo? Weather
        {
            get => _weather;
            set { _weather = value; OnPropertyChanged(); }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public bool HasWeather
        {
            get => _hasWeather;
            set { _hasWeather = value; OnPropertyChanged(); }
        }

        public string CityBackgroundUrl
        {
            get => _cityBackgroundUrl;
            set { _cityBackgroundUrl = value; OnPropertyChanged(); }
        }

        public ICommand LoadWeatherCommand { get; }

        public MainViewModel()
        {
            LoadWeatherCommand = new Command(async () => await LoadWeatherAsync());
        }

        private async Task LoadWeatherAsync()
        {
            if (string.IsNullOrWhiteSpace(City))
            {
                ErrorMessage = "Моля, въведи град.";
                HasWeather = false;
                Weather = null;
                CityBackgroundUrl = string.Empty;
                return;
            }

            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;
                HasWeather = false;

                var result = await _weatherService.GetWeatherAsync(City);

                if (result == null)
                {
                    ErrorMessage = "Неуспешно зареждане на прогнозата. Провери името на града.";
                    Weather = null;
                    HasWeather = false;
                    CityBackgroundUrl = string.Empty;
                }
                else
                {
                    Weather = result;
                    HasWeather = true;

                    CityBackgroundUrl =
                        await _cityImageService.GetCityPhotoUrlAsync(City) ?? string.Empty;
                }

            }
            catch (Exception ex)
            {
                ErrorMessage = "Възникна грешка: " + ex.Message;
                HasWeather = false;
                CityBackgroundUrl = string.Empty;
            }
            finally
            {
                IsBusy = false;
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
