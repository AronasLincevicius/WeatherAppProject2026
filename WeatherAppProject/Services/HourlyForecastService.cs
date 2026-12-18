using WeatherAppProject.Models;

namespace WeatherAppProject.Services;

public class HourlyForecastService
{
    public List<HourlyWeatherForecast> GetHourlyForecast(WeatherData weather)
    {
        //creating a list to store the hourly forecast received by the api
        var forecast = new List<HourlyWeatherForecast>();

        //making local reference to hourly heading of weatherdata.cs
        var hourly = weather.Hourly;

        //if hourly property is null evaluates to null else itll access the time property
        if (hourly?.Time == null ||
            hourly.Temperature == null ||
            hourly.WeatherCode == null ||
            hourly.PrecipitationProbability == null)
        {
            return forecast;
        }

        //making an int array called count and storing all the data captured for that hour in the array 
        int count = new[]
        {
            hourly.Time.Count,
            hourly.Temperature.Count,
            hourly.WeatherCode.Count,
            hourly.PrecipitationProbability.Count
        }.Min();

        //makes a variable of the current local time and sets minutes and seconds to zero
        DateTime currentHour = DateTime.Now.Date.AddHours(DateTime.Now.Hour);

        //finding the index of the first hourly forecast entry that is equal to or ;ater
        //than the current hour and stores it in startIndex
        int startIndex = hourly.Time.FindIndex(time => DateTime.Parse(time) >= currentHour);

        if (startIndex == -1)
            return forecast;

        //loops through the hourly weather data starting from the current hour,
        //creating a forecast object for each hour and adding it to the forecast list
        for (int i = startIndex; i < Math.Min(startIndex + 24, count); i++)
        {
            DateTime time = DateTime.Parse(hourly.Time[i]);

            forecast.Add(new HourlyWeatherForecast
            {
                Time = i == startIndex ? "Now" : time.ToString("h tt"),
                Temperature = $"{Math.Round(hourly.Temperature[i])}°",
                Icon = GetWeatherIcon(hourly.WeatherCode[i]),
                Precipitation = $"{hourly.PrecipitationProbability[i]}%"
            });
        }

        return forecast;
    }
    //returns an emoji for whatever wmo code reveived by the api
    //to be displayed in the 24 hour forecast 
    private string GetWeatherIcon(int code)
    {
        return code switch
        {
            0 => "☀️",
            1 => "🌤️",
            2 => "⛅",
            3 => "☁️",
            45 or 48 => "🌫️",
            >= 51 and <= 67 => "🌧️",
            >= 71 and <= 77 => "❄️",
            >= 80 and <= 82 => "🌦️",
            >= 85 and <= 86 => "🌨️",
            >= 95 => "⛈️",
            _ => "🌡️"
        };
    }
}