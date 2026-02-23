using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using weather.Services;

namespace weather.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly WeatherService _weatherService;
        public WeatherController(WeatherService  data)
        {
            _weatherService = data;
        }
        [HttpGet("{city?}")]
        public async Task<IActionResult> DisplayTemp(string? city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return BadRequest(new { message = "city is not provided" });
            }
            
            try
            {
                var data = await _weatherService.GetWeatherAsync(city);
                return Ok(data);
            }
            catch (Exception)
            {
                return StatusCode(500);
            }



        }
    }
}
