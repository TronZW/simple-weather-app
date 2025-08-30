using WeatherApi.Models;
using System.Text.Json;

namespace WeatherApi.Services
{
    public interface IWeatherService
    {
        Task<WeatherData?> GetWeatherAsync(string city);
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;

        public WeatherService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _apiKey = _configuration["OpenWeatherMap:ApiKey"] ?? "demo_key";
        }

        public async Task<WeatherData?> GetWeatherAsync(string city)
        {
            try
            {
                var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var json = await response.Content.ReadAsStringAsync();
                var weatherResponse = JsonSerializer.Deserialize<OpenWeatherResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (weatherResponse == null)
                {
                    return null;
                }

                return new WeatherData
                {
                    City = weatherResponse.Name,
                    Country = weatherResponse.Sys.Country,
                    Temperature = Math.Round(weatherResponse.Main.Temp, 1),
                    FeelsLike = Math.Round(weatherResponse.Main.Feels_like, 1),
                    Description = weatherResponse.Weather.FirstOrDefault()?.Description ?? "Unknown",
                    Icon = weatherResponse.Weather.FirstOrDefault()?.Icon ?? "01d",
                    Humidity = weatherResponse.Main.Humidity,
                    WindSpeed = Math.Round(weatherResponse.Wind.Speed, 1),
                    Pressure = weatherResponse.Main.Pressure,
                    DateTime = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                // Log the exception in a real application
                Console.WriteLine($"Error fetching weather data: {ex.Message}");
                return null;
            }
        }
    }
}
