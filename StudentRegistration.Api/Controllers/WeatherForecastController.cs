using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Api.DTOs;

namespace StudentRegistration.Api.Controllers;

[ApiController]
[Route("weatherforecast")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild",
        "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet]
    [ProducesResponseType<IEnumerable<WeatherForecastDto>>(StatusCodes.Status200OK)]
    public IEnumerable<WeatherForecastDto> Get()
    {
        return Enumerable.Range(1, 5).Select(index =>
        {
            var temperatureC = Random.Shared.Next(-20, 55);
            return new WeatherForecastDto(
                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                temperatureC,
                Summaries[Random.Shared.Next(Summaries.Length)]);
        });
    }
}
