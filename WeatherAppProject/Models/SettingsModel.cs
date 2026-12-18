using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherAppProject.Models
{
    internal class SettingsModel
    {

        // stores the starting colour of the background gradient
        public string BackgroundStartColor { get; set; } = "#141E30";

        // stores the ending colour of the background gradient
        public string BackgroundEndColor { get; set; } = "#243B55";

        // stores whether Fahrenheit is selected
        public bool UseFahrenheit { get; set; } = false;

        // stores the user's preferred county
        public string PreferredLocation { get; set; } = "Galway";

    }
}
