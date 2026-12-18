
using System.Text.Json;
using WeatherAppProject.Models;

namespace WeatherAppProject.Services;

public class WeatherService
{
    private readonly HttpClient _client;

    //constructor that takes existing httpclient object in to avoid creating new instances of httpclient every itteration
    public WeatherService(HttpClient client)
    {
        _client = client;
    }

    public async Task<WeatherData?> GetWeatherAsync(double latitude, double longitude)
    {   
        //making a string variable containing the api endpoint with all the information we are requesting at the end and contatinating longitude and latitude supplied
        //by user to query the api
        string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,is_day,precipitation,wind_direction_10m,wind_speed_10m,cloud_cover,visibility,uv_index&hourly=temperature_2m,weather_code,precipitation_probability&timezone=auto";

        //creating variable that holds the raw data gotten from the api
        HttpResponseMessage response = await _client.GetAsync(url);

        //ensures response was successful based on the code returned
        response.EnsureSuccessStatusCode();

        //reading the data returned by the api and storing it as a string
        string json = await response.Content.ReadAsStringAsync();

        // converting the json data into a WeatherData object so i can access the information
        // through its properties for example weatherData.Current.Temperature
        WeatherData? weatherData = JsonSerializer.Deserialize<WeatherData>(json);

        //returns that same objec tback to the mainpage to modify labels using it
        return weatherData;
    }
}
