using System;
using System.Collections.Generic;
using SmartCity.Core.Entities;
using SmartCity.Core.Services;
using SmartCity.Data.DataContext;
using SmartCity.Logic.Simulation;
using SmartCity.UI.Menu;

namespace SmartCity.UI
{
    public class Program
    {
        public static void Main()
        {
            var context = new CityContext();
            var city = new City("Smart Alexandria");

            var services = new List<Service>
                {
                    new ElectricityService(1, 220),
                    new WaterService(2, 40),
                    new TrafficService(3, 70),
                    new EmergencyService(4, 100)
                };

            var simulation = new SimulationEngine(context, city, services);
            var menu = new MainMenu(simulation);
            menu.Show();
        }
    }
}
