namespace weather.Models
{
    public class OpenWeatherApiResponse
    {
        public class CoordData
        {
            public double Lat { get; set; }
            public double Lon { get; set; }
        }

        public CoordData Coord { get; set; } = new();
        public string Name { get; set; }
        public class MainData
        {
            public double Temp { get; set; }
            public int Humidity { get; set; }
        }
        public MainData Main { get; set; } = new();
        public class WeatherData
        {
            public string? Description { get; set; }
        }
        public List<WeatherData> Weather { get; set; } = new();
    }
}
