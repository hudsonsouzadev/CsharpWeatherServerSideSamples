using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private static readonly int[] Humidities = new[]
        {
            0, 10, 20, 30, 40, 50, 60, 70, 80, 90
        };

        private static readonly double[] WindSpeeds = new[]
        {
            0.0, 10.0, 20.0, 30.0, 40.0, 50.0
        };

        private static readonly double[] Precipitations = new[]
        {
            0.0, 0.1, 0.2, 0.3, 0.4, 0.5
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        [EnableRateLimiting(RateLimitConfiguration.WeatherForecastPolicy)]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)],
                Humidity = Humidities[Random.Shared.Next(Humidities.Length)],
                WindSpeedKph = WindSpeeds[Random.Shared.Next(WindSpeeds.Length)],
                Precipitation = Precipitations[Random.Shared.Next(Precipitations.Length)]
            })
            .ToArray();
        }
    }

}