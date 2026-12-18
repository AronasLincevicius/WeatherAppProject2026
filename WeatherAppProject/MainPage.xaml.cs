
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.Json;
using WeatherAppProject.Models;
using WeatherAppProject.Services;

namespace WeatherAppProject;

public partial class MainPage : ContentPage
{

    //creating instances of objects
    private readonly WeatherService _weatherService;
    private readonly HourlyForecastService _hourlyForecastService = new HourlyForecastService();
    private SettingsModel _settings = new SettingsModel();
    private bool _useFahrenheit = false;

    // observableCollection allows me to dynamically add or remove hourly forecast
    // objects and automatically notify the ui without manually mapping each
    // forecast variable to individual labels
    public ObservableCollection<HourlyWeatherForecast> HourlyForecast { get; set; } = new();

    public MainPage()
    {
        InitializeComponent();

        //creating instance of weatherservice and make an instance of httpclient
        //im doing it this way so that i dont make a new instance of httpclient everytime i call getweatherasync()
        _weatherService = new WeatherService(new HttpClient());

        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadSettingsAsync();
    }


    private async Task LoadSettingsAsync()
    {
        // Get the path to settings.json
        string filePath = Path.Combine(FileSystem.AppDataDirectory, "settings.json");

        try
        {
            // Check whether the settings file exists
            if (File.Exists(filePath))
            {
                // Read the JSON data from the file
                string json = await File.ReadAllTextAsync(filePath);

                // Convert the JSON data back into a SettingsModel
                SettingsModel? savedSettings = JsonSerializer.Deserialize<SettingsModel>(json);

                // Check whether the settings were successfully loaded
                if (savedSettings != null)
                {
                    // Update the settings model with the saved values
                    _settings = savedSettings;
                }
            }
            else
            {
                // Create a settings file if one does not exist
                await SaveSettingsAsync();
            }

            // Apply the saved background colours
            ChangeBackground(_settings.BackgroundStartColor, _settings.BackgroundEndColor);

            // Apply the saved preferred location to the county picker
            CountyPicker.SelectedItem = _settings.PreferredLocation;

            // Load the weather for the preferred location
            CountyEnteredReceived(CountyPicker, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            // Output any errors to the debug console
            Debug.WriteLine($"Error loading settings: {ex.Message}");
        }
    }

    private async Task SaveSettingsAsync()
    {
        // Get the path to settings.json
        string filePath = Path.Combine(FileSystem.AppDataDirectory, "settings.json");

        // Convert the settings model into JSON text
        string json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        // Write the JSON data to the settings file
        await File.WriteAllTextAsync(filePath, json);
    }

    public async void ChangeTemperatureUnit(bool useFehrenheit)
    {
        _settings.UseFahrenheit = useFehrenheit;

        _useFahrenheit = useFehrenheit;
    }

    public void ChangePreferredLocation(String preferredLocation)
    {
        _settings.PreferredLocation = preferredLocation;

        DisplayAlertAsync("Settings Updated", "Your preferred location will be saved when you open the application back up", "OK");
    }

    //event handler for settings page
    private async void OpenSettingsPage(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage(this));
    }


    public void ChangeBackground(string startColor, string endColor)
    {
        // Update the settings model
        _settings.BackgroundStartColor = startColor;
        _settings.BackgroundEndColor = endColor;

        // Get the existing background gradient from the XAML
        var gradient = (LinearGradientBrush)Background;

        // Change the starting and ending gradient colours
        gradient.GradientStops[0].Color = Color.FromArgb(startColor);
        gradient.GradientStops[1].Color = Color.FromArgb(endColor);
    }


    //event handler for button
    private async void CountyEnteredReceived(object sender, EventArgs e)
    {
        //getting county from picker based on user input
        string? county = CountyPicker.SelectedItem?.ToString();

        //local variables to pass into api request
        double latitude = 0;
        double longitude = 0;

        //checking if county is valid and stops it from trying to index for a county if it hasnt been entered
        if (county != null && CountyData.Counties.TryGetValue(county, out var coordinates))
        {
            //getting coordinates from countydata.cs
            latitude = coordinates.Latitude;
            longitude = coordinates.Longitude;
        }
        else
        {
            //debug line to tell me if theres an error (almost never going to happen because its a picker with predetermined values)
            Debug.WriteLine("county not found in dictionary!");
            return;
        }

        //more debugging because i like just having it there to know whats going on in the backend
        Debug.WriteLine($"selected county: {county}");
        Debug.WriteLine($"latitude: {latitude}");
        Debug.WriteLine($"longitude: {longitude}");

        // retrieve current and hourly weather from the API
        WeatherData? weather = await _weatherService.GetWeatherAsync(latitude, longitude);

        //if api didnt return anything then exist method
        if (weather == null) { 
            Debug.WriteLine("api returned null");
            return;
        }

        // process the hourly forecast
        var forecast = _hourlyForecastService.GetHourlyForecast(weather);

        // clear previous county's forecast
        HourlyForecast.Clear();

        // add the new hourly forecast
        foreach (var hour in forecast)
        {
            HourlyForecast.Add(hour);
        }

        //debugging 
        Debug.WriteLine($"Hourly forecast entries: {HourlyForecast.Count}");

        // Check current weather data
        if (weather.Current == null)
            return;

        //more debugging 
        Debug.WriteLine($"Weather code: {weather.Current.WeatherCode}");
        Debug.WriteLine($"Cloud coverage: {weather.Current.CloudCoverage}%");
        Debug.WriteLine($"Temperature: {weather.Current.Temperature}°C");

        //local variable to hold wmo code retreived fom api under the variable WeatherCode
        int weatherCode = weather.Current.WeatherCode;

        //indexing weatherconditions in WeatherCondition.cs and changing the corresponding label to the condition provided
        if (WeatherCondition.WeatherCodes.TryGetValue(weatherCode, out string? weatherCondition))
        {
            weatherConditionLbl.Text = weatherCondition;
        }
        else
        {
            weatherConditionLbl.Text = "Unknown weather condition";
        }

        // Extract current weather values
        double temperature = weather.Current.Temperature;
        int humidity = weather.Current.Humidity;
        double windSpeed = weather.Current.WindSpeed;
        double uvIndex = weather.Current.UvIndex;

        // update labels and check if it should be displaced at fehrenheit or celsius
        if (_settings.UseFahrenheit)
        {
            // convert Celsius to Fahrenheit
            double fahrenheit = (temperature * 1.8) + 32;

            temperatureLbl.Text = $"{fahrenheit:F1}°F";
        }
        else
        {
            // display original Celsius temperature
            temperatureLbl.Text = $"{temperature:F1}°C";
        }

        locationLbl.Text = county;

    }
}
