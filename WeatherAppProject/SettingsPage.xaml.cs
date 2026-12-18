
using WeatherAppProject.Models;

namespace WeatherAppProject;

public partial class SettingsPage : ContentPage
{
    //reference to mainpage
    private MainPage _mainPage;

    public SettingsPage(MainPage mainpage)
    {
        InitializeComponent();

        //instansiating mainpage to access methods from there
        _mainPage = mainpage;
    }

    // return to mainpage
    private async void GoBack(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    // background theme
    private void ThemeChanged(object sender, EventArgs e)
    {
        switch (ThemePicker.SelectedIndex)
        {
            //midnight blue
            case 0:
                _mainPage.ChangeBackground("#141E30", "#243B55");
                break;

            //ocean blue
            case 1:
                _mainPage.ChangeBackground("#1D3557", "#457B9D");
                break;
            
            //dark gray
            case 2:
                _mainPage.ChangeBackground("#263238", "#455A64");
                break;
        }
    }

    //temperature unit
    private void TemperatureChanged(object sender, EventArgs e)
    {
        
        bool useFahrenheit = TemperaturePicker.SelectedIndex == 1;

        //send selected temperature unit to mainpage
        _mainPage.ChangeTemperatureUnit(useFahrenheit);
    }

    // Default location
    private void LocationChanged(object sender, EventArgs e)
    {
        //get the county from picket
       string preferredLocation = LocationPicker.SelectedItem!.ToString()!;

        //pass the preferred location to mainpage
        _mainPage.ChangePreferredLocation(preferredLocation);
    }
}
