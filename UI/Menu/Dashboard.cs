using System;
using SmartCity.Logic.Simulation;
using SmartCity.UI.Display;

namespace SmartCity.UI.Menu
{
    public class Dashboard
    {
        private readonly SimulationEngine _simulation;

        public Dashboard(SimulationEngine simulation)
        {
            _simulation = simulation;
        }

        public void Show()
        {
            Console.Clear();
            Console.WriteLine("=== SMART CITY DASHBOARD ===");
            var cityView = new CityStatusView(_simulation);
            cityView.Show();
            Console.WriteLine();
            Console.WriteLine("Press any key to return to Main Menu...");
            Console.ReadKey();
        }
    }
}
