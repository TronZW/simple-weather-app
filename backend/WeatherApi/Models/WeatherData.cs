namespace WeatherApi.Models
{
    public class WeatherData
    {
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double FeelsLike { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
        public int Pressure { get; set; }
        public DateTime DateTime { get; set; }
    }

    public class WeatherRequest
    {
        public string City { get; set; } = string.Empty;
    }

    // OpenWeatherMap API response models
    public class OpenWeatherResponse
    {
        public string Name { get; set; } = string.Empty;
        public Sys Sys { get; set; } = new();
        public Main Main { get; set; } = new();
        public Weather[] Weather { get; set; } = Array.Empty<Weather>();
        public Wind Wind { get; set; } = new();
    }

    public class Main
    {
        public double Temp { get; set; }
        public double Feels_like { get; set; }
        public int Humidity { get; set; }
        public int Pressure { get; set; }
    }

    public class Weather
    {
        public string Main { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    public class Wind
    {
        public double Speed { get; set; }
    }

    public class Sys
    {
        public string Country { get; set; } = string.Empty;
    }
}
