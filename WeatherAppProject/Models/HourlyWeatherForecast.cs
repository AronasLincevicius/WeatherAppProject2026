namespace WeatherAppProject.Models;

public class HourlyWeatherForecast
{
    //preparing data for the ui so it is usable
    public string Time { get; set; } = "";

    public string Icon { get; set; } = "";

    public string Temperature { get; set; } = "";

    public string Precipitation { get; set; } = "";
}