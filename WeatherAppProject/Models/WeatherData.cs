using System.Text.Json.Serialization;

namespace WeatherAppProject.Models;

//holds the weather data returned by the api
public class WeatherData
{
    //maps the current weather data from the api to a CurrentWeather object
    [JsonPropertyName("current")]
    public CurrentWeather? Current { get; set; }

    //maps the hourly weather data from the api to an HourlyWeather object
    [JsonPropertyName("hourly")]
    public HourlyWeather? Hourly { get; set; }

}

//holds the current weather information
public class CurrentWeather
{
    //maps each property to its corresponding field in the api response

    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public double AparentTemperature { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public int Humidity { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }

    [JsonPropertyName("is_day")]
    public int IsDay { get; set; }

    [JsonPropertyName("precipitation")]
    public double Precipitation { get; set; }

    [JsonPropertyName("wind_direction_10m")]
    public int WindDirection { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }

    [JsonPropertyName("cloud_cover")]
    public int CloudCoverage { get; set; }

    [JsonPropertyName("visibility")]
    public double VisibilityDistance { get; set; }

    [JsonPropertyName("uv_index")]
    public double UvIndex { get; set; }
}