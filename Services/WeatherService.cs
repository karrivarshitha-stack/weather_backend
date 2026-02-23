using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Net;
using weather.Configurations;
using weather.Models;

namespace weather.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly WeatherApiOptions _weatherApiOptions;
        public WeatherService(HttpClient client , IOptions<WeatherApiOptions> options)
        {
            _httpClient = client;
            _weatherApiOptions = options.Value;

        }
        public async Task<WeatherResponse> GetWeatherAsync(string city)
        {
            var url = $"{_weatherApiOptions.BaseUrl}weather?q={city}&appid={_weatherApiOptions.ApiKey}&units=metric";
            var response=await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Weather API is not responding {response.StatusCode}");
            }
            if (response.StatusCode== HttpStatusCode.NotFound)
            {
                throw new Exception("City Not found");
            }
            var json =await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<OpenWeatherApiResponse>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            if (apiResponse == null)
            {
                throw new Exception("Failed to deserialize weather data.");
            }


            WeatherResponse data = new WeatherResponse
            {
                City = apiResponse.Name,
                Temperature = apiResponse.Main.Temp,
                Humidity = apiResponse.Main.Humidity,
                Description=apiResponse.Weather.FirstOrDefault()?.Description,
                Latitude = apiResponse.Coord.Lat,
                Longitude = apiResponse.Coord.Lon
            };
            return data;


            
        }
    }
}
