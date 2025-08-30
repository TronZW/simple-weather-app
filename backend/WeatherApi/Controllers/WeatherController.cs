using Microsoft.AspNetCore.Mvc;
using WeatherApi.Models;
using WeatherApi.Services;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet("{city}")]
        public async Task<ActionResult<WeatherData>> GetWeather(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return BadRequest("City name is required");
            }

            var weatherData = await _weatherService.GetWeatherAsync(city);
            
            if (weatherData == null)
            {
                return NotFound($"Weather data not found for city: {city}");
            }

            return Ok(weatherData);
        }

        [HttpPost]
        public async Task<ActionResult<WeatherData>> GetWeatherByPost([FromBody] WeatherRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.City))
            {
                return BadRequest("City name is required");
            }

            var weatherData = await _weatherService.GetWeatherAsync(request.City);
            
            if (weatherData == null)
            {
                return NotFound($"Weather data not found for city: {request.City}");
            }

            return Ok(weatherData);
        }
    }
}
